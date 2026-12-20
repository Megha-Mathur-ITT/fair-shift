using System.ComponentModel.DataAnnotations;
using FairShift.WebAPI.Common.Constants;

namespace FairShift.WebAPI.Repository.Models.RequestModels;

public class RegisterRequest
{
    [Required]
    [StringLength(120, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 8)]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$", ErrorMessage = ResponseMessages.PasswordNeedsLetterAndNumber)]
    public string Password { get; set; } = string.Empty;
}
