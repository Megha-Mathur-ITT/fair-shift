using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Service.Services.Assignments;
using FairShift.WebAPI.Service.Services.Audit;
using FairShift.WebAPI.Service.Services.Events;
using FairShift.WebAPI.Service.Services.Notifications;
using FairShift.WebAPI.Service.Services.Shifts;
using FairShift.WebAPI.Test.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using static FairShift.WebAPI.Test.Assignments.TechFestScenario;

namespace FairShift.WebAPI.Test.Assignments;

public class AssignmentServiceTests
{
    private const int KaranId = 10;
    private const int RahulId = 11;
    private const int PriyaId = 13;

    private readonly TechFestScenario _scenario = new();
    private readonly InMemoryNotificationRepository _notificationRepository = new();
    private readonly InMemoryAuditLogRepository _auditLogRepository = new();
    private readonly User _rahul;
    private readonly User _priya;

    public AssignmentServiceTests()
    {
        _rahul = _scenario.AddVolunteer(RahulId, "Rahul Sharma", Registration);
        _priya = _scenario.AddVolunteer(PriyaId, "Priya Nair", FirstAid);
    }

    [Fact]
    public async Task S53_ManualAssign_IsPendingUntilTheAcceptWithinHoursDeadline()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration);
        _scenario.SetAcceptWithinHours(12);

        var assignment = await Service().AssignAsync(registrationDesk.Id, RahulId, KaranId);

        Assert.Equal(AssignmentStatus.Pending, assignment.Status);
        Assert.Equal(FixedTimeProvider.DefaultNow.UtcDateTime.AddHours(12), assignment.ResponseDeadline);
        Assert.Equal(KaranId, Assert.Single(registrationDesk.Assignments).AssignedByUserId);
    }

    [Fact]
    public async Task S42_ManualAssign_StoresANotificationForTheVolunteer()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration);

        var assignment = await Service().AssignAsync(registrationDesk.Id, RahulId, KaranId);

        var notification = Assert.Single(_notificationRepository.SavedNotifications);
        Assert.Equal(RahulId, notification.UserId);
        Assert.Equal(NotificationType.AssignmentCreated, notification.Type);
        Assert.Contains("Registration Desk AM (Tech Fest 2027)", notification.Body);
        Assert.Equal(assignment.AssignmentId, notification.RelatedEntityId);
    }

    [Fact]
    public async Task F24_ManualAssign_LeavesAnAuditRowNamingTheCoordinator()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration);

        await Service().AssignAsync(registrationDesk.Id, RahulId, KaranId);

        var auditLog = Assert.Single(_auditLogRepository.SavedLogs);
        Assert.Equal(KaranId, auditLog.ActorUserId);
        Assert.Equal(AuditActions.AssignmentCreated, auditLog.Action);
        Assert.Equal(nameof(Assignment), auditLog.EntityType);
    }

    [Fact]
    public async Task S30_ManualAssign_ListsEveryFailingRuleAndSavesNothing()
    {
        var eveningFirstAid = _scenario.AddShift(1, "Evening First Aid", 17, 21, FirstAid);

        var exception = await Assert.ThrowsAsync<RuleViolationException>(
            () => Service().AssignAsync(eveningFirstAid.Id, RahulId, KaranId));

        Assert.Equal("Rahul Sharma cannot take Evening First Aid.", exception.Message);
        Assert.Equal(2, exception.Reasons.Count);
        Assert.Contains(exception.Reasons, reason => reason.Contains("required skill First Aid"));
        Assert.Contains(exception.Reasons, reason => reason.Contains("outside the stated availability"));
        Assert.Empty(eveningFirstAid.Assignments);
        Assert.Empty(_notificationRepository.SavedNotifications);
    }

    [Fact]
    public async Task S34_FullShift_CannotTakeAnotherVolunteer()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, headcount: 1);
        _scenario.Hold(registrationDesk, _priya);

        var exception = await Assert.ThrowsAsync<RuleViolationException>(
            () => Service().AssignAsync(registrationDesk.Id, RahulId, KaranId));

        Assert.Contains("The shift is full", Assert.Single(exception.Reasons));
    }

    [Fact]
    public async Task UserWhoIsNotAVolunteerOnTheEvent_CannotBeAssigned()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13);
        _scenario.UserRepository.SavedUsers.Add(new User { Id = 30, Name = "Outsider" });

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => Service().AssignAsync(registrationDesk.Id, 30, KaranId));

        Assert.Equal(ErrorCodes.NotEventVolunteer, exception.ErrorCode);
    }

    [Fact]
    public async Task S52_InactiveVolunteer_CannotBeAssigned()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration);
        _rahul.AccountStatus = AccountStatus.Inactive;

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => Service().AssignAsync(registrationDesk.Id, RahulId, KaranId));

        Assert.Equal(ErrorCodes.VolunteerInactive, exception.ErrorCode);
    }

    [Fact]
    public async Task VolunteerAlreadyOnTheShift_IsRejected()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration);
        _scenario.Hold(registrationDesk, _rahul, AssignmentStatus.Pending);

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => Service().AssignAsync(registrationDesk.Id, RahulId, KaranId));

        Assert.Equal(ErrorCodes.AlreadyAssigned, exception.ErrorCode);
    }

    [Fact]
    public async Task StartedShift_CannotGetNewVolunteers()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration);
        var duringTheShift = new DateTimeOffset(DayOne.AddHours(10), TimeSpan.Zero);

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => Service(duringTheShift).AssignAsync(registrationDesk.Id, RahulId, KaranId));

        Assert.Equal(ErrorCodes.ShiftAlreadyStarted, exception.ErrorCode);
    }

    [Fact]
    public async Task BR09_ClosedEvent_RejectsAssignment()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration);
        _scenario.TechFest.Status = EventStatus.Closed;

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => Service().AssignAsync(registrationDesk.Id, RahulId, KaranId));

        Assert.Equal(ErrorCodes.EventClosed, exception.ErrorCode);
    }

    [Fact]
    public async Task S41_RemovingAVolunteer_ReopensTheirPlace()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, headcount: 1);
        var priyasAssignment = _scenario.Hold(registrationDesk, _priya);

        await Service().RemoveAsync(registrationDesk.Id, PriyaId, KaranId);
        var rahulsAssignment = await Service().AssignAsync(registrationDesk.Id, RahulId, KaranId);

        Assert.Equal(AssignmentStatus.Removed, priyasAssignment.Status);
        Assert.Equal(AssignmentStatus.Pending, rahulsAssignment.Status);
    }

    [Fact]
    public async Task S41_RemovedVolunteer_IsNotifiedAndTheRemovalIsAudited()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13);
        _scenario.Hold(registrationDesk, _priya);

        await Service().RemoveAsync(registrationDesk.Id, PriyaId, KaranId);

        var notification = Assert.Single(_notificationRepository.SavedNotifications);
        Assert.Equal(PriyaId, notification.UserId);
        Assert.Equal(NotificationType.DeclinedOrRemoved, notification.Type);
        Assert.Equal(AuditActions.AssignmentRemoved, Assert.Single(_auditLogRepository.SavedLogs).Action);
    }

    [Fact]
    public async Task RemovingSomeoneNotOnTheShift_IsNotFound()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13);

        await Assert.ThrowsAsync<NotFoundException>(() => Service().RemoveAsync(registrationDesk.Id, RahulId, KaranId));
    }

    [Fact]
    public async Task S39_AcceptBeforeTheDeadline_BecomesConfirmed()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration);
        var pending = await Service().AssignAsync(registrationDesk.Id, RahulId, KaranId);

        var accepted = await Service().AcceptAsync(pending.AssignmentId, RahulId);

        Assert.Equal(AssignmentStatus.Confirmed, accepted.Status);
        Assert.Equal(AssignmentStatus.Confirmed, Assert.Single(registrationDesk.Assignments).Status);
        Assert.NotNull(registrationDesk.Assignments.Single().RespondedAt);
        Assert.Contains(_auditLogRepository.SavedLogs, log => log.Action == AuditActions.AssignmentAccepted);
    }

    [Fact]
    public async Task S40_DeclineBeforeTheDeadline_ReopensThePlaceAndNotifiesTheCoordinator()
    {
        var firstAidDesk = _scenario.AddShift(1, "First-aid Desk", 9, 13, FirstAid, headcount: 1);
        _scenario.MemberRepository.SavedMembers.Add(new EventMember
        {
            EventId = _scenario.TechFest.Id,
            UserId = KaranId,
            Role = EventRole.Coordinator
        });
        var pending = await Service().AssignAsync(firstAidDesk.Id, PriyaId, KaranId);

        await Service().DeclineAsync(pending.AssignmentId, PriyaId);
        var replacement = await Service().AssignAsync(firstAidDesk.Id, PriyaId, KaranId);

        Assert.Equal(AssignmentStatus.Declined, firstAidDesk.Assignments.Single(a => a.Status == AssignmentStatus.Declined).Status);
        Assert.Equal(AssignmentStatus.Pending, replacement.Status);
        Assert.Contains(
            _notificationRepository.SavedNotifications,
            notification => notification.UserId == KaranId && notification.Type == NotificationType.DeclinedOrRemoved);
    }

    [Fact]
    public async Task S54_PendingPastTheDeadline_ExpiresAndReopensThePlace()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration, headcount: 1);
        var overdue = _scenario.Hold(registrationDesk, _rahul, AssignmentStatus.Pending);
        overdue.ResponseDeadline = FixedTimeProvider.DefaultNow.UtcDateTime.AddHours(-1);

        var nextAssignment = await Service().AssignAsync(registrationDesk.Id, RahulId, KaranId);

        Assert.Equal(AssignmentStatus.Expired, overdue.Status);
        Assert.Equal(AssignmentStatus.Pending, nextAssignment.Status);
        Assert.Contains(
            _notificationRepository.SavedNotifications,
            notification => notification.UserId == RahulId && notification.Type == NotificationType.AssignmentExpired);
    }

    [Fact]
    public async Task AcceptAfterTheDeadline_IsRejectedAndThePlaceReopens()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration);
        var overdue = _scenario.Hold(registrationDesk, _rahul, AssignmentStatus.Pending);
        overdue.ResponseDeadline = FixedTimeProvider.DefaultNow.UtcDateTime.AddHours(-1);

        var exception = await Assert.ThrowsAsync<ConflictException>(() => Service().AcceptAsync(overdue.Id, RahulId));

        Assert.Equal(ErrorCodes.AssignmentNotPending, exception.ErrorCode);
        Assert.Equal(AssignmentStatus.Expired, overdue.Status);
    }

    [Fact]
    public async Task S37_ApplyWhenEveryRulePasses_IsConfirmedStraightAway()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration);

        var assignment = await Service().ApplyAsync(registrationDesk.Id, RahulId);

        Assert.Equal(AssignmentStatus.Confirmed, assignment.Status);
        Assert.Null(assignment.ResponseDeadline);
        Assert.Empty(_notificationRepository.SavedNotifications);
        Assert.Equal(AuditActions.ShiftApplied, Assert.Single(_auditLogRepository.SavedLogs).Action);
    }

    [Fact]
    public async Task S38_ApplyWhenARuleFails_ExplainsWhyAndSavesNothing()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration);
        var overlappingDesk = _scenario.AddShift(2, "Sound Check", 10, 14);
        _scenario.Hold(registrationDesk, _rahul);

        var exception = await Assert.ThrowsAsync<RuleViolationException>(
            () => Service().ApplyAsync(overlappingDesk.Id, RahulId));

        Assert.Contains("Already on Registration Desk AM", Assert.Single(exception.Reasons));
        Assert.Empty(overlappingDesk.Assignments);
    }

    private AssignmentService Service(DateTimeOffset? now = null)
    {
        var timeProvider = new FixedTimeProvider(now);
        var eventLifecycle = new EventLifecycle(_scenario.EventRepository, timeProvider);
        var eligibilityChecker = new AssignmentEligibilityChecker(
            _scenario.UserRepository,
            _scenario.MemberRepository,
            _scenario.ProposedAssignmentBuilder(timeProvider),
            AssignmentRules.CreateEngine());
        var notificationService = new NotificationService(
            _notificationRepository, timeProvider, NullLogger<NotificationService>.Instance);
        var notifier = new AssignmentNotifier(notificationService, _scenario.MemberRepository, timeProvider);
        var expiry = new PendingAssignmentExpiry(_scenario.AssignmentRepository, notifier, timeProvider);
        var writer = new PendingAssignmentWriter(
            _scenario.AssignmentRepository,
            _scenario.RuleSettingsService(timeProvider),
            notifier,
            new AuditTrail(_auditLogRepository, timeProvider),
            timeProvider);

        return new AssignmentService(
            expiry,
            new ChangeableShiftFinder(_scenario.ShiftRepository, eventLifecycle),
            eligibilityChecker,
            writer,
            _scenario.AssignmentRepository,
            notifier,
            new AuditTrail(_auditLogRepository, timeProvider),
            timeProvider);
    }
}
