using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Users;

public interface IProfileService
{
    Task<CurrentUserResponse> UpdateNameAsync(int userId, string name);
}
