using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Service.Services.Events;
using FairShift.WebAPI.Test.Fakes;

namespace FairShift.WebAPI.Test.Events;

public class EventLifecycleTests
{
    private readonly InMemoryEventRepository _eventRepository = new();

    [Theory]
    [InlineData("2027-01-11", EventStatus.Scheduled)]
    [InlineData("2027-01-12", EventStatus.InProgress)]
    [InlineData("2027-01-14", EventStatus.InProgress)]
    [InlineData("2027-01-15", EventStatus.Completed)]
    public async Task A13_StatusFollowsTheCalendar(string today, EventStatus expectedStatus)
    {
        _eventRepository.SavedEvents.Add(DemoEvents.TechFest());

        var techFest = await LifecycleOn(today).GetCurrentAsync(1);

        Assert.Equal(expectedStatus, techFest.Status);
    }

    [Fact]
    public async Task A13_ClosedEvent_StaysClosedWhateverTheDate()
    {
        _eventRepository.SavedEvents.Add(DemoEvents.ClosedMeetup());

        var meetup = await LifecycleOn("2026-11-01").GetCurrentAsync(3);

        Assert.Equal(EventStatus.Closed, meetup.Status);
    }

    [Fact]
    public async Task A13_UnchangedStatuses_AreNotSavedAgain()
    {
        _eventRepository.SavedEvents.AddRange([DemoEvents.TechFest(), DemoEvents.CharityDrive()]);

        await LifecycleOn("2027-01-01").RefreshStatusesAsync(_eventRepository.SavedEvents);

        Assert.Equal(0, _eventRepository.SaveCount);
    }

    [Fact]
    public async Task FinishedEvent_IsMarkedCompletedAndRejectsChanges()
    {
        _eventRepository.SavedEvents.Add(DemoEvents.FinishedWorkshop());

        var exception = await Assert.ThrowsAsync<ConflictException>(() => LifecycleOn("2026-12-19").GetChangeableAsync(4));

        Assert.Equal(ErrorCodes.EventCompleted, exception.ErrorCode);
        Assert.Equal(EventStatus.Completed, _eventRepository.SavedEvents.Single().Status);
    }

    [Fact]
    public async Task UnknownEvent_IsReportedAsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => LifecycleOn("2026-12-19").GetCurrentAsync(99));
    }

    private EventLifecycle LifecycleOn(string today)
    {
        var now = new DateTimeOffset(DateTime.Parse(today).AddHours(10), TimeSpan.Zero);
        return new EventLifecycle(_eventRepository, new FixedTimeProvider(now));
    }
}
