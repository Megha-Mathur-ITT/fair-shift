namespace FairShift.WebAPI.Authorization;

public static class AuthorizationPolicies
{
    public const string PlatformAdmin = nameof(PlatformAdmin);
    public const string EventCoordinator = nameof(EventCoordinator);
    public const string EventVolunteer = nameof(EventVolunteer);
    public const string EventViewer = nameof(EventViewer);
    public const string EventCreator = nameof(EventCreator);
}
