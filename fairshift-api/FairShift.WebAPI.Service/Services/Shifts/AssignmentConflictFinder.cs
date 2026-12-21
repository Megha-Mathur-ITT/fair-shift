using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Service.Services.Shifts;

// TODO: delegate to the RuleEngine once it exists so all six assignment rules are re-checked.
internal class AssignmentConflictFinder : IAssignmentConflictFinder
{
    private readonly IAssignmentRepository _assignmentRepository;

    public AssignmentConflictFinder(IAssignmentRepository assignmentRepository)
    {
        _assignmentRepository = assignmentRepository;
    }

    public async Task<IReadOnlyList<string>> FindConflictsAsync(Shift shift)
    {
        var assignments = await _assignmentRepository.GetActiveForShiftAsync(shift.Id);
        if (assignments.Count == 0)
        {
            return [];
        }

        var volunteerIds = assignments.Select(assignment => assignment.VolunteerId).ToList();
        var otherAssignments = (await _assignmentRepository.GetActiveForVolunteersAsync(volunteerIds))
            .Where(other => other.ShiftId != shift.Id)
            .ToList();

        var conflicts = new List<string>();
        if (assignments.Count > shift.Headcount)
        {
            conflicts.Add(string.Format(ResponseMessages.ConflictOverCapacity, assignments.Count, shift.Headcount));
        }
        foreach (var volunteer in assignments.Select(assignment => assignment.Volunteer))
        {
            conflicts.AddRange(FindMissingSkill(shift, volunteer));
            conflicts.AddRange(FindOverlaps(shift, volunteer, otherAssignments));
        }
        return conflicts;
    }

    private static IEnumerable<string> FindMissingSkill(Shift shift, User volunteer)
    {
        if (shift.RequiredSkill is null || volunteer.UserSkills.Any(skill => skill.SkillId == shift.RequiredSkill.Id))
        {
            return [];
        }
        return [string.Format(ResponseMessages.ConflictMissingSkill, volunteer.Name, shift.RequiredSkill.Name)];
    }

    private static IEnumerable<string> FindOverlaps(Shift shift, User volunteer, List<Assignment> otherAssignments)
    {
        return otherAssignments
            .Where(other => other.VolunteerId == volunteer.Id && Overlaps(shift, other.Shift))
            .Select(other => string.Format(
                ResponseMessages.ConflictOverlap,
                volunteer.Name,
                other.Shift.Title,
                other.Shift.StartTime,
                other.Shift.EndTime));
    }

    private static bool Overlaps(Shift shift, Shift otherShift)
    {
        return shift.StartTime < otherShift.EndTime && otherShift.StartTime < shift.EndTime;
    }
}
