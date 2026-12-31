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
    public const string EventCompleted = "EVENT_COMPLETED";
    public const string EventDatesInvalid = "EVENT_DATES_INVALID";
    public const string EventDatesExcludeShifts = "EVENT_DATES_EXCLUDE_SHIFTS";
    public const string ShiftTimeInvalid = "SHIFT_TIME_INVALID";
    public const string ShiftOutsideEventDates = "SHIFT_OUTSIDE_EVENT_DATES";
    public const string ShiftHeadcountInvalid = "SHIFT_HEADCOUNT_INVALID";
    public const string ShiftCancelled = "SHIFT_CANCELLED";
    public const string ShiftAlreadyStarted = "SHIFT_ALREADY_STARTED";
    public const string SkillRetired = "SKILL_RETIRED";
    public const string SkillAlreadyExists = "SKILL_ALREADY_EXISTS";
    public const string AvailabilityInvalid = "AVAILABILITY_INVALID";
    public const string AccountAlreadyActive = "ACCOUNT_ALREADY_ACTIVE";
    public const string ReactivationAlreadyPending = "REACTIVATION_ALREADY_PENDING";
    public const string ReactivationAlreadyReviewed = "REACTIVATION_ALREADY_REVIEWED";
    public const string EventProposalAlreadyPending = "EVENT_PROPOSAL_ALREADY_PENDING";
    public const string JoinRequestAlreadyPending = "JOIN_REQUEST_ALREADY_PENDING";
    public const string AlreadyEventMember = "ALREADY_EVENT_MEMBER";
    public const string RequestAlreadyReviewed = "REQUEST_ALREADY_REVIEWED";
    public const string AssignmentRulesFailed = "ASSIGNMENT_RULES_FAILED";
    public const string NotEventVolunteer = "NOT_EVENT_VOLUNTEER";
    public const string VolunteerInactive = "VOLUNTEER_INACTIVE";
    public const string AlreadyAssigned = "ALREADY_ASSIGNED";
    public const string AssignmentNotPending = "ASSIGNMENT_NOT_PENDING";
    public const string AssignmentNotYours = "ASSIGNMENT_NOT_YOURS";
    public const string AssignmentDeadlinePassed = "ASSIGNMENT_DEADLINE_PASSED";
    public const string MatchingStrategyNotEnabled = "MATCHING_STRATEGY_NOT_ENABLED";
}
