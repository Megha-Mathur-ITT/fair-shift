using System.ComponentModel.DataAnnotations;
using FairShift.WebAPI.Repository.Models.RequestModels;

namespace FairShift.WebAPI.Test.Auth;

public class RegisterRequestValidationTests
{
    [Theory]
    [InlineData("not-an-email")]
    [InlineData("megha123@gmail")]
    [InlineData("megha@gmail.")]
    public void S03_InvalidEmail_ReportsEmailFieldError(string invalidEmail)
    {
        var request = ValidRequest();
        request.Email = invalidEmail;

        Assert.Contains(nameof(RegisterRequest.Email), InvalidFields(request));
    }

    [Theory]
    [InlineData("short1")]
    [InlineData("onlyletters")]
    [InlineData("12345678")]
    public void S03_WeakPassword_ReportsPasswordFieldError(string weakPassword)
    {
        var request = ValidRequest();
        request.Password = weakPassword;

        Assert.Contains(nameof(RegisterRequest.Password), InvalidFields(request));
    }

    [Fact]
    public void S01_ValidRequest_HasNoErrors()
    {
        Assert.Empty(InvalidFields(ValidRequest()));
    }

    private static RegisterRequest ValidRequest() => new()
    {
        Name = "Rahul Sharma",
        Email = "rahul@fairshift.demo",
        Password = "Password123!"
    };

    private static List<string> InvalidFields(RegisterRequest request)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true);
        return results.SelectMany(result => result.MemberNames).ToList();
    }
}
