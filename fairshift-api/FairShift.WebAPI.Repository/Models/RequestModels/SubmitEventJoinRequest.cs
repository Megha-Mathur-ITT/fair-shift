using System.ComponentModel.DataAnnotations;

namespace FairShift.WebAPI.Repository.Models.RequestModels;

public class SubmitEventJoinRequest
{
    [StringLength(500)]
    public string? Message { get; set; }
}
