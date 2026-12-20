using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Entities;

public class Assignment
{
    public int Id { get; set; }
    public int ShiftId { get; set; }
    public int VolunteerId { get; set; }
    public AssignmentStatus Status { get; set; }
    public int? AssignedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ResponseDeadline { get; set; }
    public DateTime? RespondedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public Shift Shift { get; set; } = null!;
    public User Volunteer { get; set; } = null!;
    public User? AssignedByUser { get; set; }
}
