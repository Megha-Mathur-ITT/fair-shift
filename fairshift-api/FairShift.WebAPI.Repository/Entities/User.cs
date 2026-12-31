using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Entities;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsPlatformAdmin { get; set; }
    public AccountStatus AccountStatus { get; set; } = AccountStatus.Active;
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public ICollection<EventMember> EventMemberships { get; set; } = new List<EventMember>();
    public ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
    public ICollection<AvailabilityWindow> AvailabilityWindows { get; set; } = new List<AvailabilityWindow>();
    public ICollection<Assignment> AssignmentsAsVolunteer { get; set; } = new List<Assignment>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public ICollection<ReactivationRequest> ReactivationRequests { get; set; } = new List<ReactivationRequest>();
}
