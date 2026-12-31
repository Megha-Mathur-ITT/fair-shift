using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Test.Fakes;

internal static class DemoEvents
{
    public static Event TechFest() => new()
    {
        Id = 1,
        Title = "Tech Fest 2027",
        Venue = "Main Campus",
        StartDate = new DateOnly(2027, 1, 12),
        EndDate = new DateOnly(2027, 1, 14),
        Status = EventStatus.Scheduled
    };

    public static Event CharityDrive() => new()
    {
        Id = 2,
        Title = "Charity Drive",
        Venue = "Community Hall",
        StartDate = new DateOnly(2027, 1, 15),
        EndDate = new DateOnly(2027, 1, 16),
        Status = EventStatus.Scheduled
    };

    public static Event ClosedMeetup() => new()
    {
        Id = 3,
        Title = "Closed Meetup",
        Venue = "Library",
        StartDate = new DateOnly(2026, 11, 2),
        EndDate = new DateOnly(2026, 11, 2),
        Status = EventStatus.Closed
    };

    public static Event FinishedWorkshop() => new()
    {
        Id = 4,
        Title = "Finished Workshop",
        Venue = "Lab 2",
        StartDate = new DateOnly(2026, 12, 1),
        EndDate = new DateOnly(2026, 12, 2),
        Status = EventStatus.InProgress
    };
}
