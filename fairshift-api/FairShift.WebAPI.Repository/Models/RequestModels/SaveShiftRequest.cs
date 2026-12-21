using System.ComponentModel.DataAnnotations;

namespace FairShift.WebAPI.Repository.Models.RequestModels;

/// <summary>Start and end are event-local wall-clock times (no time zone), like availability windows.</summary>
public class SaveShiftRequest
{
    [Required]
    [StringLength(160, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public DateTime? StartTime { get; set; }

    [Required]
    public DateTime? EndTime { get; set; }

    public int? RequiredSkillId { get; set; }

    [Required]
    public int? Headcount { get; set; }
}
