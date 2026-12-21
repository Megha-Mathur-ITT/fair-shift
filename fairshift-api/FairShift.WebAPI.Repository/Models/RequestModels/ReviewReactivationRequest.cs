using System.ComponentModel.DataAnnotations;

namespace FairShift.WebAPI.Repository.Models.RequestModels;

public class ReviewReactivationRequest
{
    [StringLength(500)]
    public string? AdminNote { get; set; }
}
