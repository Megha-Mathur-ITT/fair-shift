using System.ComponentModel.DataAnnotations;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Models.RequestModels;

public class CreateEventRequest : UpdateEventRequest
{
    [Required]
    [EnumDataType(typeof(MatchingStrategyType))]
    public MatchingStrategyType? MatchingStrategy { get; set; }
}
