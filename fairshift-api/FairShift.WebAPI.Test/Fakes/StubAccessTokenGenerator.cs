using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Service.Services.Security;

namespace FairShift.WebAPI.Test.Fakes;

internal class StubAccessTokenGenerator : IAccessTokenGenerator
{
    public AccessToken Generate(User user) => new($"token-for-{user.Id}", DateTime.UnixEpoch);
}
