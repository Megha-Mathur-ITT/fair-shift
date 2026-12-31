using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;
using FairShift.WebAPI.Service.Services.Events;

namespace FairShift.WebAPI.Service.Services.Reporting;

internal class CrossEventReportService : ICrossEventReportService
{
    private readonly IEventRepository _eventRepository;
    private readonly IEventLifecycle _eventLifecycle;
    private readonly ICoverageService _coverageService;
    private readonly IHoursReportService _hoursReportService;

    public CrossEventReportService(
        IEventRepository eventRepository,
        IEventLifecycle eventLifecycle,
        ICoverageService coverageService,
        IHoursReportService hoursReportService)
    {
        _eventRepository = eventRepository;
        _eventLifecycle = eventLifecycle;
        _coverageService = coverageService;
        _hoursReportService = hoursReportService;
    }

    public async Task<CrossEventReportResponse> GetCrossEventReportAsync()
    {
        var events = await _eventRepository.GetAllAsync();
        await _eventLifecycle.RefreshStatusesAsync(events);

        var summaries = new List<EventReportSummaryResponse>();
        foreach (var @event in events)
        {
            summaries.Add(await ToSummaryAsync(@event.Id, @event.Status));
        }

        return new CrossEventReportResponse(summaries);
    }

    private async Task<EventReportSummaryResponse> ToSummaryAsync(int eventId, EventStatus status)
    {
        var coverage = await _coverageService.GetCoverageAsync(eventId);
        var hours = await _hoursReportService.GetHoursAsync(eventId);
        return new EventReportSummaryResponse(
            coverage.EventId,
            coverage.EventTitle,
            status,
            coverage.RequiredPlaces,
            coverage.FilledPlaces,
            coverage.UnderstaffedShiftCount,
            hours.Volunteers);
    }
}
