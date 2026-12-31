using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Rules;

namespace FairShift.WebAPI.Service.Services.Shifts;

internal class AssignmentConflictFinder : IAssignmentConflictFinder
{
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly IProposedAssignmentBuilder _proposedAssignmentBuilder;
    private readonly IRuleEngine _ruleEngine;

    public AssignmentConflictFinder(
        IAssignmentRepository assignmentRepository,
        IProposedAssignmentBuilder proposedAssignmentBuilder,
        IRuleEngine ruleEngine)
    {
        _assignmentRepository = assignmentRepository;
        _proposedAssignmentBuilder = proposedAssignmentBuilder;
        _ruleEngine = ruleEngine;
    }

    public async Task<IReadOnlyList<string>> FindConflictsAsync(Shift shift)
    {
        var assignments = await _assignmentRepository.GetActiveForShiftAsync(shift.Id);

        var conflicts = new List<string>();
        if (assignments.Count > shift.Headcount)
        {
            conflicts.Add(string.Format(ResponseMessages.ConflictOverCapacity, assignments.Count, shift.Headcount));
        }
        foreach (var volunteer in assignments.Select(assignment => assignment.Volunteer))
        {
            conflicts.AddRange(await FindVolunteerConflictsAsync(shift, volunteer));
        }
        return conflicts;
    }

    private async Task<IEnumerable<string>> FindVolunteerConflictsAsync(Shift shift, User volunteer)
    {
        var proposal = (await _proposedAssignmentBuilder.BuildForVolunteerAsync(volunteer.Id, [shift])).Single();
        return _ruleEngine.FindAllFailures(proposal)
            .Where(failure => failure.RuleCode != RuleCodes.ShiftCapacity)
            .Select(failure => string.Format(ResponseMessages.ConflictForVolunteer, volunteer.Name, failure.Reason));
    }
}
