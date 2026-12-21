using System.ComponentModel.DataAnnotations;

namespace FairShift.WebAPI.Repository.Models.RequestModels;

public class SubmitEventProposalRequest : CreateEventRequest
{
    [StringLength(500)]
    public string? Message { get; set; }
}
