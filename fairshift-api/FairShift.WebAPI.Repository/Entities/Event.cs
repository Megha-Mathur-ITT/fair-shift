using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Entities;

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Venue { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public MatchingStrategyType MatchingStrategy { get; set; } = MatchingStrategyType.LeastLoaded;
    public EventStatus Status { get; set; } = EventStatus.Scheduled;
    public int CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    public User CreatedByUser { get; set; } = null!;
    public ICollection<Shift> Shifts { get; set; } = new List<Shift>();
    public ICollection<EventMember> Members { get; set; } = new List<EventMember>();
}
