using System.ComponentModel.DataAnnotations;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Models.RequestModels;

public class UpdateMatchingStrategyRequest
{
    [Required]
    [EnumDataType(typeof(MatchingStrategyType))]
    public MatchingStrategyType? MatchingStrategy { get; set; }
}
