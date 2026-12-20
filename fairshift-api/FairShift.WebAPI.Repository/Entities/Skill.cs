namespace FairShift.WebAPI.Repository.Entities;

public class Skill
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
    public ICollection<Shift> Shifts { get; set; } = new List<Shift>();
}
