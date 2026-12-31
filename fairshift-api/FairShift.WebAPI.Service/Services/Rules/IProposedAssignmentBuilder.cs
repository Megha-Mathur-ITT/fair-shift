using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Service.Services.Rules;

internal interface IProposedAssignmentBuilder
{
    Task<IReadOnlyList<ProposedAssignment>> BuildForVolunteerAsync(int volunteerId, IReadOnlyCollection<Shift> shifts);

    Task<IReadOnlyList<ProposedAssignment>> BuildForShiftAsync(Shift shift, IReadOnlyCollection<User> volunteers);
}
