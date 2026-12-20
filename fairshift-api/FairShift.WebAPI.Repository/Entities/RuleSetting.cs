namespace FairShift.WebAPI.Repository.Entities;

public class RuleSetting
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; }
    public int? UpdatedByUserId { get; set; }

    public User? UpdatedByUser { get; set; }
}
