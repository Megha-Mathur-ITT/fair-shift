using System.ComponentModel.DataAnnotations;
using FairShift.WebAPI.Common.Constants;

namespace FairShift.WebAPI.Repository.Models.RequestModels;

public class CreateSkillRequest
{
    [Required]
    [StringLength(80, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(40, MinimumLength = 2)]
    [RegularExpression(ValidationPatterns.SkillCode, ErrorMessage = ResponseMessages.SkillCodeFormat)]
    public string Code { get; set; } = string.Empty;
}
