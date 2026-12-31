namespace FairShift.WebAPI.Service.Services.Audit;

internal interface IAuditTrail
{
    Task RecordAsync(AuditEntry entry);
}
