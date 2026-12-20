namespace FairShift.WebAPI.Common.Constants;

public static class ResponseMessages
{
    public const string RegistrationSuccessful = "Registration successful. You can now log in.";
    public const string EmailAlreadyRegistered = "An account with this email already exists.";
    public const string InvalidCredentials = "Invalid email or password.";
    public const string AccountInactive = "Your account is inactive. You can submit a reactivation request to the Admin.";
    public const string EmailNeedsDomain = "Enter a full email address, for example name@example.com.";
    public const string PasswordNeedsLetterAndNumber = "Password must contain at least one letter and one number.";
    public const string UserNotFound = "User {0} was not found.";
    public const string UnexpectedError = "Something went wrong. Please try again.";
}
