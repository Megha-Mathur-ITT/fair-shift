using System.ComponentModel.DataAnnotations;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Repository.Models.RequestModels;

public class UpdateAccountStatusRequest
{
    [Required]
    [EnumDataType(typeof(AccountStatus))]
    public AccountStatus? AccountStatus { get; set; }
}
