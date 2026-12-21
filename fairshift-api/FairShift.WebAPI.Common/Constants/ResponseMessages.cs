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

    public const string LastActiveAdmin =
        "At least one active Admin must remain. Make another user an Admin before changing this account.";

    public const string EventNotFound = "Event {0} was not found.";
    public const string EventClosed = "Event {0} is closed and can no longer be changed.";
    public const string MembershipNotFound = "User {0} is not a member of event {1}.";

    public const string SkillNotFound = "Skill {0} was not found.";
    public const string SkillCodeAlreadyExists = "A skill with code '{0}' already exists.";
    public const string SkillNameAlreadyExists = "A skill named '{0}' already exists.";
    public const string SkillCodeFormat = "Skill code may contain only letters, numbers and underscores.";

    public const string ReactivationRequestSubmitted =
        "Reactivation request sent. You can log in once an Admin approves it.";
    public const string AccountAlreadyActive = "This account is already active. You can log in.";
    public const string ReactivationAlreadyPending =
        "A reactivation request for this account is already waiting for Admin review.";
    public const string ReactivationRequestNotFound = "Reactivation request {0} was not found.";
    public const string ReactivationAlreadyReviewed = "Reactivation request {0} has already been {1}.";
}
