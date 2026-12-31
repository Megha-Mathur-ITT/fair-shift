using System.ComponentModel.DataAnnotations;

namespace FairShift.WebAPI.Repository.Models.RequestModels;

public class UpdatePlatformAdminRequest
{
    [Required]
    public bool? IsPlatformAdmin { get; set; }
}
