using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.RuleSettings;

namespace FairShift.WebAPI.Service.Services.Rules;

internal class ProposedAssignmentBuilder : IProposedAssignmentBuilder
{
    private readonly IUserRepository _userRepository;
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly IRuleSettingsService _ruleSettingsService;

    public ProposedAssignmentBuilder(
        IUserRepository userRepository,
        IAssignmentRepository assignmentRepository,
        IRuleSettingsService ruleSettingsService)
    {
        _userRepository = userRepository;
        _assignmentRepository = assignmentRepository;
        _ruleSettingsService = ruleSettingsService;
    }

    public async Task<IReadOnlyList<ProposedAssignment>> BuildForVolunteerAsync(
        int volunteerId,
        IReadOnlyCollection<Shift> shifts)
    {
        var volunteer = await _userRepository.FindWithSkillsAndAvailabilityAsync(volunteerId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.UserNotFound, volunteerId));
        var heldShifts = (await _assignmentRepository.GetActiveForVolunteersAsync([volunteerId]))
            .Select(assignment => assignment.Shift)
            .ToList();
        var settings = await GetRuleSettingsAsync();

        return shifts
            .Select(shift => new ProposedAssignment(shift, volunteer, OtherThan(shift, heldShifts), settings))
            .ToList();
    }

    public async Task<IReadOnlyList<ProposedAssignment>> BuildForShiftAsync(
        Shift shift,
        IReadOnlyCollection<User> volunteers)
    {
        var volunteerIds = volunteers.Select(volunteer => volunteer.Id).ToList();
        var heldShiftsByVolunteer = (await _assignmentRepository.GetActiveForVolunteersAsync(volunteerIds))
            .ToLookup(assignment => assignment.VolunteerId, assignment => assignment.Shift);
        var settings = await GetRuleSettingsAsync();

        return volunteers
            .Select(volunteer => new ProposedAssignment(
                shift,
                volunteer,
                OtherThan(shift, heldShiftsByVolunteer[volunteer.Id]),
                settings))
            .ToList();
    }

    private static List<Shift> OtherThan(Shift shift, IEnumerable<Shift> heldShifts)
    {
        return heldShifts.Where(heldShift => heldShift.Id != shift.Id).ToList();
    }

    private async Task<AssignmentRuleSettings> GetRuleSettingsAsync()
    {
        var ruleSettings = await _ruleSettingsService.GetRuleSettingsAsync();
        return new AssignmentRuleSettings(ruleSettings.MaxHoursPerDay, ruleSettings.MinRestGapMinutes);
    }
}
