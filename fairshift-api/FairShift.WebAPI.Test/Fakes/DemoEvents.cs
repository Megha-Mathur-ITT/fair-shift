using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Test.Fakes;

internal static class DemoEvents
{
    public static Event TechFest() => new() { Id = 1, Title = "Tech Fest 2027", Status = EventStatus.Scheduled };

    public static Event CharityDrive() => new() { Id = 2, Title = "Charity Drive", Status = EventStatus.Scheduled };

    public static Event ClosedMeetup() => new() { Id = 3, Title = "Closed Meetup", Status = EventStatus.Closed };
}
