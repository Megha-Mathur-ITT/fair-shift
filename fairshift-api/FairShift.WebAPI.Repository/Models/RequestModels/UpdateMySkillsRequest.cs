using System.ComponentModel.DataAnnotations;

namespace FairShift.WebAPI.Repository.Models.RequestModels;

public class UpdateMySkillsRequest
{
    [Required]
    public List<int> SkillIds { get; set; } = [];
}
