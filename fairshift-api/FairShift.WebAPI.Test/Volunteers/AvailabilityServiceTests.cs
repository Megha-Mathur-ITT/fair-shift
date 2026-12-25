using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Service.Services.Volunteers;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Volunteers;

public class AvailabilityServiceTests
{
    private const int RahulId = 11;
    private const int PriyaId = 13;

    private readonly InMemoryAvailabilityWindowRepository _availabilityWindowRepository = new();
    private readonly AvailabilityService _availabilityService;

    public AvailabilityServiceTests()
    {
        _availabilityService = new AvailabilityService(_availabilityWindowRepository);
    }

    [Fact]
    public async Task S24_WeeklyWindows_AreStoredAndReturned()
    {
        await _availabilityService.ReplaceAvailabilityAsync(RahulId, [
            Window(DayOfWeek.Wednesday, 13, 18),
            Window(DayOfWeek.Tuesday, 9, 17)
        ]);

        var windows = await _availabilityService.GetAvailabilityAsync(RahulId);

        Assert.Equal([DayOfWeek.Tuesday, DayOfWeek.Wednesday], windows.Select(window => window.DayOfWeek));
        Assert.Equal(new TimeOnly(9, 0), windows[0].StartTime);
        Assert.Equal(new TimeOnly(17, 0), windows[0].EndTime);
    }

    [Fact]
    public async Task S24_SavingAgain_ReplacesThePreviousWindows()
    {
        await _availabilityService.ReplaceAvailabilityAsync(RahulId, [Window(DayOfWeek.Tuesday, 9, 17)]);

        var windows = await _availabilityService.ReplaceAvailabilityAsync(RahulId, [Window(DayOfWeek.Friday, 10, 12)]);

        Assert.Equal(DayOfWeek.Friday, Assert.Single(windows).DayOfWeek);
    }

    [Fact]
    public async Task SavingAnEmptyList_ClearsAvailability()
    {
        await _availabilityService.ReplaceAvailabilityAsync(RahulId, [Window(DayOfWeek.Tuesday, 9, 17)]);

        Assert.Empty(await _availabilityService.ReplaceAvailabilityAsync(RahulId, []));
    }

    [Fact]
    public async Task SavingOwnWindows_LeavesOtherVolunteersUntouched()
    {
        await _availabilityService.ReplaceAvailabilityAsync(PriyaId, [Window(DayOfWeek.Monday, 9, 12)]);

        await _availabilityService.ReplaceAvailabilityAsync(RahulId, [Window(DayOfWeek.Tuesday, 9, 17)]);

        Assert.Single(await _availabilityService.GetAvailabilityAsync(PriyaId));
    }

    [Theory]
    [InlineData(17, 9)]
    [InlineData(9, 9)]
    public async Task WindowNotEndingAfterItStarts_IsRejected(int startHour, int endHour)
    {
        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _availabilityService.ReplaceAvailabilityAsync(RahulId, [Window(DayOfWeek.Tuesday, startHour, endHour)]));

        Assert.Equal(ErrorCodes.AvailabilityInvalid, exception.ErrorCode);
    }

    [Fact]
    public async Task OverlappingWindowsOnTheSameDay_AreRejectedAndNothingIsSaved()
    {
        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _availabilityService.ReplaceAvailabilityAsync(RahulId, [
                Window(DayOfWeek.Tuesday, 9, 13),
                Window(DayOfWeek.Tuesday, 12, 17)
            ]));

        Assert.Equal(ErrorCodes.AvailabilityInvalid, exception.ErrorCode);
        Assert.Empty(_availabilityWindowRepository.SavedWindows);
    }

    [Fact]
    public async Task TouchingWindowsOnTheSameDay_AreAllowed()
    {
        var windows = await _availabilityService.ReplaceAvailabilityAsync(RahulId, [
            Window(DayOfWeek.Tuesday, 9, 13),
            Window(DayOfWeek.Tuesday, 13, 17)
        ]);

        Assert.Equal(2, windows.Count);
    }

    private static AvailabilityWindowRequest Window(DayOfWeek day, int startHour, int endHour) => new()
    {
        DayOfWeek = day,
        StartTime = new TimeOnly(startHour, 0),
        EndTime = new TimeOnly(endHour, 0)
    };
}
