using System.ComponentModel.DataAnnotations;

namespace FairShift.WebAPI.Repository.Models.RequestModels;

public class AssignVolunteerRequest
{
    [Required]
    public int? VolunteerId { get; set; }
}
