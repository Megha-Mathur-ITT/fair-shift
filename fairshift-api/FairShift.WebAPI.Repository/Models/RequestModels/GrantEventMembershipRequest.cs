using System.ComponentModel.DataAnnotations;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Models.RequestModels;

public class GrantEventMembershipRequest
{
    [Required]
    [EnumDataType(typeof(EventRole))]
    public EventRole? Role { get; set; }
}
