namespace FairShift.WebAPI.Common.Constants;

public static class NotificationMessages
{
    public const string AssignedTitle = "New shift assignment";
    public const string AssignedBody =
        "You have been assigned to {0} ({1}) on {2:ddd d MMM, HH:mm}-{3:HH:mm}. Please accept by {4:ddd d MMM, HH:mm}.";
    public const string RemovedTitle = "Removed from a shift";
    public const string RemovedBody = "You are no longer on {0} ({1}) on {2:ddd d MMM, HH:mm}-{3:HH:mm}.";
    public const string DeclinedTitle = "Volunteer declined a shift";
    public const string DeclinedBody =
        "{0} declined {1} ({2}) on {3:ddd d MMM, HH:mm}-{4:HH:mm}. The place is open again.";
    public const string ExpiredTitle = "Shift assignment expired";
    public const string ExpiredBody =
        "You did not accept {0} ({1}) on {2:ddd d MMM, HH:mm}-{3:HH:mm} in time. The place has been reopened.";
    public const string UnderstaffedTitle = "Shift is understaffed";
    public const string UnderstaffedBody =
        "{0} ({1}) starts at {2:ddd d MMM, HH:mm} with {3} of {4} places filled.";
    public const string ReminderTitle = "Shift reminder";
    public const string ReminderBody =
        "{0} ({1}) starts at {2:ddd d MMM, HH:mm}. Please be ready.";
}
