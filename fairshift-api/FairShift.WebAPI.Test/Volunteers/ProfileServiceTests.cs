using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Service.Services.Users;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Volunteers;

public class ProfileServiceTests
{
    private readonly InMemoryUserRepository _userRepository = new();
    private readonly ProfileService _profileService;

    public ProfileServiceTests()
    {
        _userRepository.SavedUsers.Add(DemoUsers.Rahul());
        _profileService = new ProfileService(_userRepository, new FixedTimeProvider());
    }

    [Fact]
    public async Task UpdatingName_SavesTrimmedNameAndKeepsEmailAndMemberships()
    {
        var profile = await _profileService.UpdateNameAsync(11, "  Rahul K. Sharma ");

        Assert.Equal("Rahul K. Sharma", profile.Name);
        Assert.Equal("rahul@fairshift.demo", profile.Email);
        Assert.Single(profile.EventMemberships);
        Assert.Equal(FixedTimeProvider.DefaultNow.UtcDateTime, _userRepository.SavedUsers.Single().UpdatedAt);
    }

    [Fact]
    public async Task UnknownUser_IsReportedAsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _profileService.UpdateNameAsync(99, "Nobody"));
    }
}
