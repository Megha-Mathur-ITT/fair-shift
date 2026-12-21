using FairShift.WebAPI.Authorization;
using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Service.Services.Events;
using FairShift.WebAPI.Test.Auth;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Admin;

public class EventMembershipServiceTests
{
    private const int TechFestId = 1;
    private const int CharityDriveId = 2;
    private const int ClosedMeetupId = 3;
    private const int KaranId = 10;
    private const int PriyaId = 13;

    private readonly InMemoryEventMemberRepository _memberRepository = new();
    private readonly EventMembershipService _membershipService;

    public EventMembershipServiceTests()
    {
        var eventRepository = new InMemoryEventRepository();
        eventRepository.SavedEvents.AddRange(
            [DemoEvents.TechFest(), DemoEvents.CharityDrive(), DemoEvents.ClosedMeetup()]);
        var userRepository = new InMemoryUserRepository();
        userRepository.SavedUsers.AddRange([DemoUsers.Karan(), DemoUsers.PriyaWithoutRoles()]);

        _membershipService = new EventMembershipService(
            eventRepository,
            _memberRepository,
            userRepository,
            new FixedTimeProvider());
    }

    [Fact]
    public async Task S07_AdminMakesUserCoordinator_UserCanManageThatEvent()
    {
        var response = await _membershipService.GrantMembershipAsync(TechFestId, PriyaId, EventRole.Coordinator);

        Assert.Equal("Tech Fest 2027", response.EventTitle);
        Assert.True(await CanCoordinateAsync(PriyaId, TechFestId));
    }

    [Fact]
    public async Task S07_CoordinatorOfOneEvent_CannotManageAnotherEvent()
    {
        await _membershipService.GrantMembershipAsync(TechFestId, PriyaId, EventRole.Coordinator);

        Assert.False(await CanCoordinateAsync(PriyaId, CharityDriveId));
    }

    [Fact]
    public async Task S51_UserCoordinatesOneEventAndVolunteersOnAnother()
    {
        await _membershipService.GrantMembershipAsync(TechFestId, KaranId, EventRole.Coordinator);
        await _membershipService.GrantMembershipAsync(CharityDriveId, KaranId, EventRole.Volunteer);

        Assert.True(await _memberRepository.HasRoleAsync(TechFestId, KaranId, EventRole.Coordinator));
        Assert.True(await _memberRepository.HasRoleAsync(CharityDriveId, KaranId, EventRole.Volunteer));
        Assert.False(await CanCoordinateAsync(KaranId, CharityDriveId));
    }

    [Fact]
    public async Task GrantingAnExistingMember_ChangesTheirRoleWithoutDuplicating()
    {
        await _membershipService.GrantMembershipAsync(TechFestId, PriyaId, EventRole.Volunteer);

        await _membershipService.GrantMembershipAsync(TechFestId, PriyaId, EventRole.Coordinator);

        var membership = Assert.Single(_memberRepository.SavedMembers);
        Assert.Equal(EventRole.Coordinator, membership.Role);
    }

    [Fact]
    public async Task RevokedMember_LosesAccessToTheEvent()
    {
        await _membershipService.GrantMembershipAsync(TechFestId, PriyaId, EventRole.Coordinator);

        await _membershipService.RevokeMembershipAsync(TechFestId, PriyaId);

        Assert.Empty(_memberRepository.SavedMembers);
        Assert.False(await CanCoordinateAsync(PriyaId, TechFestId));
    }

    [Fact]
    public async Task ClosedEvent_MembershipsCannotChange()
    {
        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _membershipService.GrantMembershipAsync(ClosedMeetupId, PriyaId, EventRole.Volunteer));

        Assert.Equal(ErrorCodes.EventClosed, exception.ErrorCode);
    }

    [Theory]
    [InlineData(99, PriyaId)]
    [InlineData(TechFestId, 999)]
    public async Task UnknownEventOrUser_IsReportedAsNotFound(int eventId, int userId)
    {
        await Assert.ThrowsAsync<NotFoundException>(
            () => _membershipService.GrantMembershipAsync(eventId, userId, EventRole.Volunteer));
    }

    [Fact]
    public async Task RevokingANonMember_IsReportedAsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(
            () => _membershipService.RevokeMembershipAsync(TechFestId, PriyaId));
    }

    private async Task<bool> CanCoordinateAsync(int userId, int eventId)
    {
        var context = EventCoordinatorHandlerTests.AuthorizationContextFor(userId, eventId);
        await new EventCoordinatorHandler(_memberRepository).HandleAsync(context);
        return context.HasSucceeded;
    }
}
