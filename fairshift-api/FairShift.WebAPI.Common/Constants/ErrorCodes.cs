namespace FairShift.WebAPI.Common.Constants;

public static class ErrorCodes
{
    public const string Conflict = "CONFLICT";
    public const string NotFound = "NOT_FOUND";
    public const string InvalidCredentials = "INVALID_CREDENTIALS";
    public const string AccountInactive = "ACCOUNT_INACTIVE";
    public const string EmailAlreadyRegistered = "EMAIL_ALREADY_REGISTERED";
    public const string LastActiveAdmin = "LAST_ACTIVE_ADMIN";
    public const string EventClosed = "EVENT_CLOSED";
    public const string SkillAlreadyExists = "SKILL_ALREADY_EXISTS";
    public const string AccountAlreadyActive = "ACCOUNT_ALREADY_ACTIVE";
    public const string ReactivationAlreadyPending = "REACTIVATION_ALREADY_PENDING";
    public const string ReactivationAlreadyReviewed = "REACTIVATION_ALREADY_REVIEWED";
}
