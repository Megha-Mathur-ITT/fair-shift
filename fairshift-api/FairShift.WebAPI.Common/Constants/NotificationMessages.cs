namespace FairShift.WebAPI.Common.Constants;

public static class NotificationMessages
{
    public const string AssignedTitle = "New shift assignment";
    public const string AssignedBody =
        "You have been assigned to {0} ({1}) on {2:ddd d MMM, HH:mm}-{3:HH:mm}. Please accept by {4:ddd d MMM, HH:mm}.";
    public const string RemovedTitle = "Removed from a shift";
    public const string RemovedBody = "You are no longer on {0} ({1}) on {2:ddd d MMM, HH:mm}-{3:HH:mm}.";
}
