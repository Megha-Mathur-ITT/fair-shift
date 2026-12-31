using System.ComponentModel.DataAnnotations;

namespace FairShift.WebAPI.Repository.Models.RequestModels;

public class UpdateEventRequest
{
    [Required]
    [StringLength(160, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(160, MinimumLength = 2)]
    public string Venue { get; set; } = string.Empty;

    [Required]
    public DateOnly? StartDate { get; set; }

    [Required]
    public DateOnly? EndDate { get; set; }
}
