using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Service.Services.Security;

public record AccessToken(string Value, DateTime ExpiresAt);

public interface IAccessTokenGenerator
{
    AccessToken Generate(User user);
}
