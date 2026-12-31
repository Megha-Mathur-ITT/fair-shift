using System.ComponentModel.DataAnnotations;

namespace FairShift.WebAPI.Repository.Models.RequestModels;

public class UpdateRuleSettingsRequest
{
    [Required]
    [Range(1, 24)]
    public int? MaxHoursPerDay { get; set; }

    [Required]
    [Range(0, 720)]
    public int? MinRestGapMinutes { get; set; }

    [Required]
    [Range(1, 168)]
    public int? ReminderLeadHours { get; set; }

    [Required]
    [Range(1, 168)]
    public int? AcceptWithinHours { get; set; }
}
