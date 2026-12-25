using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Service.Services.Volunteers;

internal class AvailabilityService : IAvailabilityService
{
    private readonly IAvailabilityWindowRepository _availabilityWindowRepository;

    public AvailabilityService(IAvailabilityWindowRepository availabilityWindowRepository)
    {
        _availabilityWindowRepository = availabilityWindowRepository;
    }

    public async Task<IReadOnlyList<AvailabilityWindowResponse>> GetAvailabilityAsync(int userId)
    {
        var windows = await _availabilityWindowRepository.GetByUserAsync(userId);
        return windows.Select(ToResponse).ToList();
    }

    public async Task<IReadOnlyList<AvailabilityWindowResponse>> ReplaceAvailabilityAsync(
        int userId,
        IReadOnlyList<AvailabilityWindowRequest> windows)
    {
        var newWindows = windows.Select(window => ToEntity(userId, window)).ToList();
        AvailabilityWindowValidator.EnsureValid(newWindows);

        _availabilityWindowRepository.RemoveRange(await _availabilityWindowRepository.GetByUserAsync(userId));
        _availabilityWindowRepository.AddRange(newWindows);
        await _availabilityWindowRepository.SaveChangesAsync();

        return await GetAvailabilityAsync(userId);
    }

    private static AvailabilityWindow ToEntity(int userId, AvailabilityWindowRequest window)
    {
        return new AvailabilityWindow
        {
            UserId = userId,
            DayOfWeek = window.DayOfWeek!.Value,
            StartTime = window.StartTime!.Value,
            EndTime = window.EndTime!.Value
        };
    }

    private static AvailabilityWindowResponse ToResponse(AvailabilityWindow window)
    {
        return new AvailabilityWindowResponse(window.DayOfWeek, window.StartTime, window.EndTime);
    }
}
