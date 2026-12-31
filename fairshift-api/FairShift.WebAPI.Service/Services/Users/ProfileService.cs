using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Service.Services.Users;

internal class ProfileService : IProfileService
{
    private readonly IUserRepository _userRepository;
    private readonly TimeProvider _timeProvider;

    public ProfileService(IUserRepository userRepository, TimeProvider timeProvider)
    {
        _userRepository = userRepository;
        _timeProvider = timeProvider;
    }

    public async Task<CurrentUserResponse> UpdateNameAsync(int userId, string name)
    {
        var user = await _userRepository.FindWithMembershipsByIdAsync(userId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.UserNotFound, userId));

        user.Name = name.Trim();
        user.UpdatedAt = _timeProvider.GetUtcNow().UtcDateTime;
        await _userRepository.SaveChangesAsync();

        return user.ToCurrentUserResponse();
    }
}
