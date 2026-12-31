namespace FairShift.WebAPI.Repository.Entities;

public class Shift
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int? RequiredSkillId { get; set; }
    public int Headcount { get; set; }
    public bool IsCancelled { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public Event Event { get; set; } = null!;
    public Skill? RequiredSkill { get; set; }
    public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
}
