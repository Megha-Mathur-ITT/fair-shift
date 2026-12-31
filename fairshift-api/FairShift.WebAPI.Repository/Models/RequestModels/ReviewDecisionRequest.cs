using System.ComponentModel.DataAnnotations;

namespace FairShift.WebAPI.Repository.Models.RequestModels;

public class ReviewDecisionRequest
{
    [StringLength(500)]
    public string? ReviewNote { get; set; }
}
