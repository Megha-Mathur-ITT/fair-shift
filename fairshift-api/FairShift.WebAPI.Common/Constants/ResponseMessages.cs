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
    public const string EventCompleted = "Event {0} has finished. Only closing it is still allowed.";
    public const string EventEndsBeforeStart = "The event end date cannot be before the start date.";
    public const string EventStartsInPast = "The event cannot start in the past.";
    public const string EventDatesExcludeShifts =
        "{0} shift(s) would fall outside the new dates. Move or cancel them first.";
    public const string ShiftNotFound = "Shift {0} was not found.";
    public const string ShiftEndsBeforeStart = "The shift must end after it starts.";
    public const string ShiftOutsideEventDates = "The shift must fall within the event dates ({0:d MMM yyyy} to {1:d MMM yyyy}).";
    public const string ShiftHeadcountTooLow = "Headcount must be at least 1.";
    public const string ShiftCancelled = "Shift {0} is cancelled and can no longer be changed.";
    public const string ShiftAlreadyStarted = "Shift {0} has already started and can no longer be cancelled.";
    public const string SkillRetired = "Skill {0} is retired and cannot be used on new shifts.";
    public const string SkillNotSelectable = "Skill {0} is retired and can no longer be added to a profile.";

    public const string ConflictOverCapacity = "{0} volunteers are assigned but the headcount is now {1}.";
    public const string ConflictForVolunteer = "{0}: {1}";

    public const string RuleOverlap = "Already on {0} until {1:HH:mm} ({1:dd MMM}).";
    public const string RuleMaxHoursPerDay =
        "Would work {0:0.##} hours on {1:dd MMM}: {2:0.##} hours already assigned and the daily limit is {3} hours.";
    public const string RuleMinRestGap =
        "Only {0} minutes of rest next to {1}; the minimum break is {2} minutes, so {3} more minutes are needed.";
    public const string RuleMissingSkill = "Does not have the required skill {0}.";
    public const string RuleShiftFull = "The shift is full: {0} of {1} places are taken.";
    public const string RuleOutsideAvailability = "The shift ({0:ddd HH:mm}-{1:HH:mm}) is outside the stated availability.";

    public const string AvailabilityEndsBeforeStart = "Availability on {0} must end after it starts.";
    public const string AvailabilityWindowsOverlap = "Availability windows on {0} overlap. Combine them into one window.";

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

    public const string EventProposalNotFound = "Event proposal {0} was not found.";
    public const string EventProposalAlreadyPending =
        "You already have an event proposal waiting for Admin review.";
    public const string JoinRequestNotFound = "Join request {0} was not found.";
    public const string JoinRequestAlreadyPending =
        "You have already asked to join {0}. Its coordinator will review the request.";
    public const string AlreadyEventMember = "{0} is already a member of {1}.";
    public const string SelfAlreadyEventMember = "You are already a member of {0}.";
    public const string RequestAlreadyReviewed = "This request has already been {0}.";

    public const string AssignmentRulesFailed = "{0} cannot take {1}.";
    public const string NotEventVolunteer = "{0} is not a volunteer on {1}.";
    public const string VolunteerInactive = "{0} is inactive and cannot be assigned.";
    public const string AlreadyAssigned = "{0} is already on {1}.";
    public const string AssignmentNotFound = "Volunteer {0} is not assigned to {1}.";
    public const string ShiftStartedVolunteersLocked =
        "Shift {0} has already started, so its volunteers can no longer be changed.";
    public const string NotificationNotFound = "Notification {0} was not found.";
    public const string AssignmentNotFoundById = "Assignment {0} was not found.";
    public const string AssignmentNotYours = "You can only respond to your own assignments.";
    public const string AssignmentNotPending = "This assignment is no longer waiting for a response.";
    public const string AssignmentDeadlinePassed =
        "The response deadline for {0} has passed. The place has been reopened.";
    public const string MatchingStrategyNotEnabled =
        "The {0} matching strategy is not enabled yet. Choose Least loaded to auto-assign.";
}
