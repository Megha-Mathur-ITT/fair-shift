using System.ComponentModel.DataAnnotations;
using FairShift.WebAPI.Repository.Models.RequestModels;

namespace FairShift.WebAPI.Test.Admin;

public class UpdateRuleSettingsRequestValidationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(25)]
    public void S13_MaxHoursOutsideOneDay_IsRejected(int maxHoursPerDay)
    {
        var request = ValidRequest();
        request.MaxHoursPerDay = maxHoursPerDay;

        Assert.Contains(nameof(UpdateRuleSettingsRequest.MaxHoursPerDay), InvalidFields(request));
    }

    [Fact]
    public void S14_NegativeRestGap_IsRejected()
    {
        var request = ValidRequest();
        request.MinRestGapMinutes = -1;

        Assert.Contains(nameof(UpdateRuleSettingsRequest.MinRestGapMinutes), InvalidFields(request));
    }

    [Fact]
    public void MissingValue_IsRejected()
    {
        var request = ValidRequest();
        request.AcceptWithinHours = null;

        Assert.Contains(nameof(UpdateRuleSettingsRequest.AcceptWithinHours), InvalidFields(request));
    }

    [Fact]
    public void S13_S14_ValidRequest_HasNoErrors()
    {
        Assert.Empty(InvalidFields(ValidRequest()));
    }

    private static UpdateRuleSettingsRequest ValidRequest() => new()
    {
        MaxHoursPerDay = 10,
        MinRestGapMinutes = 45,
        ReminderLeadHours = 24,
        AcceptWithinHours = 24
    };

    private static List<string> InvalidFields(UpdateRuleSettingsRequest request)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true);
        return results.SelectMany(result => result.MemberNames).ToList();
    }
}
