using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Service.Services.Rules;

internal record ProposedAssignment(
    Shift Shift,
    User Volunteer,
    IReadOnlyList<Shift> OtherHeldShifts,
    AssignmentRuleSettings Settings);
