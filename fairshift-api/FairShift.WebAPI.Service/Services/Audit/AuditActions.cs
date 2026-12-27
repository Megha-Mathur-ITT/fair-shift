namespace FairShift.WebAPI.Service.Services.Audit;

internal static class AuditActions
{
    public const string AssignmentCreated = nameof(AssignmentCreated);
    public const string AssignmentRemoved = nameof(AssignmentRemoved);
    public const string ShiftApplied = nameof(ShiftApplied);
    public const string AssignmentAccepted = nameof(AssignmentAccepted);
    public const string AssignmentDeclined = nameof(AssignmentDeclined);
}
