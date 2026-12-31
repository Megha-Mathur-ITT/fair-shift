using System.ComponentModel.DataAnnotations;

namespace FairShift.WebAPI.Repository.Models.RequestModels;

public class UpdateAvailabilityRequest
{
    [Required]
    public List<AvailabilityWindowRequest> Windows { get; set; } = [];
}

public class AvailabilityWindowRequest
{
    [Required]
    public DayOfWeek? DayOfWeek { get; set; }

    [Required]
    public TimeOnly? StartTime { get; set; }

    [Required]
    public TimeOnly? EndTime { get; set; }
}
