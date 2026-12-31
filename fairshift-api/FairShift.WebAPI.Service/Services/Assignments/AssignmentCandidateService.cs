using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Rules;

namespace FairShift.WebAPI.Service.Services.Assignments;

internal class AssignmentCandidateService : IAssignmentCandidateService
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IUserRepository _userRepository;
    private readonly IProposedAssignmentBuilder _proposedAssignmentBuilder;
    private readonly IRuleEngine _ruleEngine;
    private readonly IPendingAssignmentExpiry _pendingAssignmentExpiry;

    public AssignmentCandidateService(
        IShiftRepository shiftRepository,
        IUserRepository userRepository,
        IProposedAssignmentBuilder proposedAssignmentBuilder,
        IRuleEngine ruleEngine,
        IPendingAssignmentExpiry pendingAssignmentExpiry)
    {
        _shiftRepository = shiftRepository;
        _userRepository = userRepository;
        _proposedAssignmentBuilder = proposedAssignmentBuilder;
        _ruleEngine = ruleEngine;
        _pendingAssignmentExpiry = pendingAssignmentExpiry;
    }

    public async Task<IReadOnlyList<AssignmentCandidateResponse>> GetCandidatesAsync(int shiftId)
    {
        await _pendingAssignmentExpiry.ExpireOverdueAsync();
        var shift = await _shiftRepository.FindByIdAsync(shiftId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.ShiftNotFound, shiftId));
        var volunteers = (await _userRepository.GetActiveVolunteersOfEventAsync(shift.EventId))
            .Where(volunteer => !shift.IsHeldBy(volunteer.Id))
            .ToList();

        var proposals = await _proposedAssignmentBuilder.BuildForShiftAsync(shift, volunteers);
        return proposals
            .Select(ToCandidate)
            .OrderByDescending(candidate => candidate.CanBeAssigned)
            .ThenBy(candidate => candidate.Name)
            .ToList();
    }

    private AssignmentCandidateResponse ToCandidate(ProposedAssignment proposal)
    {
        var volunteer = proposal.Volunteer;
        var reasons = _ruleEngine.FindAllFailures(proposal).Select(failure => failure.Reason).ToList();
        var skillNames = volunteer.UserSkills.Select(userSkill => userSkill.Skill.Name).Order().ToList();
        return new AssignmentCandidateResponse(volunteer.Id, volunteer.Name, skillNames, reasons.Count == 0, reasons);
    }
}
