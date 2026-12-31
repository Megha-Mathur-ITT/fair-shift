using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Entities;

public class EventMember
{
    public int EventId { get; set; }
    public int UserId { get; set; }
    public EventRole Role { get; set; }
    public DateTime CreatedAt { get; set; }

    public Event Event { get; set; } = null!;
    public User User { get; set; } = null!;
}
