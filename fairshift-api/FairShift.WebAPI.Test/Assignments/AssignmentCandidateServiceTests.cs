using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Service.Services.Assignments;
using FairShift.WebAPI.Test.Fakes;
using static FairShift.WebAPI.Test.Assignments.TechFestScenario;

namespace FairShift.WebAPI.Test.Assignments;

public class AssignmentCandidateServiceTests
{
    private readonly TechFestScenario _scenario = new();

    [Fact]
    public async Task AssignableVolunteers_AreListedFirst_OthersShowTheirReasons()
    {
        var firstAidDesk = _scenario.AddShift(1, "First-aid Desk", 9, 13, FirstAid);
        _scenario.AddVolunteer(11, "Rahul Sharma", Registration);
        _scenario.AddVolunteer(13, "Priya Nair", FirstAid);

        var candidates = await Service().GetCandidatesAsync(firstAidDesk.Id);

        Assert.Equal(["Priya Nair", "Rahul Sharma"], candidates.Select(candidate => candidate.Name));
        Assert.True(candidates[0].CanBeAssigned);
        Assert.Empty(candidates[0].Reasons);
        Assert.False(candidates[1].CanBeAssigned);
        Assert.Equal("Does not have the required skill First Aid.", Assert.Single(candidates[1].Reasons));
    }

    [Fact]
    public async Task VolunteersAlreadyOnTheShift_AreNotCandidates()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration);
        var rahul = _scenario.AddVolunteer(11, "Rahul Sharma", Registration);
        _scenario.AddVolunteer(14, "Vol One", Registration);
        _scenario.Hold(registrationDesk, rahul, AssignmentStatus.Pending);

        var candidate = Assert.Single(await Service().GetCandidatesAsync(registrationDesk.Id));

        Assert.Equal("Vol One", candidate.Name);
    }

    [Fact]
    public async Task S52_InactiveVolunteers_AreNotCandidates()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13, Registration);
        _scenario.AddVolunteer(11, "Rahul Sharma", Registration).AccountStatus = AccountStatus.Inactive;

        Assert.Empty(await Service().GetCandidatesAsync(registrationDesk.Id));
    }

    [Fact]
    public async Task Candidate_ShowsTheirSkills()
    {
        var registrationDesk = _scenario.AddShift(1, "Registration Desk AM", 9, 13);
        _scenario.AddVolunteer(11, "Rahul Sharma", Registration);

        var candidate = Assert.Single(await Service().GetCandidatesAsync(registrationDesk.Id));

        Assert.Equal(["Registration"], candidate.SkillNames);
    }

    private AssignmentCandidateService Service()
    {
        var timeProvider = new FixedTimeProvider();
        return new AssignmentCandidateService(
            _scenario.ShiftRepository,
            _scenario.UserRepository,
            _scenario.ProposedAssignmentBuilder(timeProvider),
            AssignmentRules.CreateEngine(),
            TestAssignmentExpiry.Create(_scenario.AssignmentRepository, _scenario.MemberRepository, timeProvider));
    }
}
