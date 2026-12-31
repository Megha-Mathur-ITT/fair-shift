namespace FairShift.WebAPI.Common.Constants;

public static class ValidationPatterns
{
    public const string EmailWithDottedDomain = @"^[^@\s]+@[^@\s.]+(\.[^@\s.]+)+$";
    public const string LetterAndNumber = @"^(?=.*[A-Za-z])(?=.*\d).+$";
    public const string SkillCode = "^[A-Za-z0-9_]+$";
}
