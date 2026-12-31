using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Rules;

namespace FairShift.WebAPI.Service.Services.Assignments;

internal class AssignmentEligibilityChecker : IAssignmentEligibilityChecker
{
    private readonly IUserRepository _userRepository;
    private readonly IEventMemberRepository _eventMemberRepository;
    private readonly IProposedAssignmentBuilder _proposedAssignmentBuilder;
    private readonly IRuleEngine _ruleEngine;

    public AssignmentEligibilityChecker(
        IUserRepository userRepository,
        IEventMemberRepository eventMemberRepository,
        IProposedAssignmentBuilder proposedAssignmentBuilder,
        IRuleEngine ruleEngine)
    {
        _userRepository = userRepository;
        _eventMemberRepository = eventMemberRepository;
        _proposedAssignmentBuilder = proposedAssignmentBuilder;
        _ruleEngine = ruleEngine;
    }

    public async Task<User> EnsureCanTakeAsync(Shift shift, int volunteerId)
    {
        var volunteer = await _userRepository.FindWithSkillsAndAvailabilityAsync(volunteerId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.UserNotFound, volunteerId));

        EnsureActive(volunteer);
        await EnsureVolunteersOnEventAsync(shift, volunteer);
        EnsureNotAlreadyOn(shift, volunteer);
        await EnsureRulesPassAsync(shift, volunteer);
        return volunteer;
    }

    private static void EnsureActive(User volunteer)
    {
        if (volunteer.AccountStatus != AccountStatus.Active)
        {
            throw new BusinessRuleException(
                string.Format(ResponseMessages.VolunteerInactive, volunteer.Name), ErrorCodes.VolunteerInactive);
        }
    }

    private async Task EnsureVolunteersOnEventAsync(Shift shift, User volunteer)
    {
        if (!await _eventMemberRepository.HasRoleAsync(shift.EventId, volunteer.Id, EventRole.Volunteer))
        {
            throw new BusinessRuleException(
                string.Format(ResponseMessages.NotEventVolunteer, volunteer.Name, shift.Event.Title),
                ErrorCodes.NotEventVolunteer);
        }
    }

    private static void EnsureNotAlreadyOn(Shift shift, User volunteer)
    {
        if (shift.IsHeldBy(volunteer.Id))
        {
            throw new ConflictException(
                string.Format(ResponseMessages.AlreadyAssigned, volunteer.Name, shift.Title), ErrorCodes.AlreadyAssigned);
        }
    }

    private async Task EnsureRulesPassAsync(Shift shift, User volunteer)
    {
        var proposal = (await _proposedAssignmentBuilder.BuildForShiftAsync(shift, [volunteer])).Single();
        var failures = _ruleEngine.FindAllFailures(proposal);
        if (failures.Count > 0)
        {
            throw new RuleViolationException(
                string.Format(ResponseMessages.AssignmentRulesFailed, volunteer.Name, shift.Title),
                failures.Select(failure => failure.Reason).ToList());
        }
    }
}
