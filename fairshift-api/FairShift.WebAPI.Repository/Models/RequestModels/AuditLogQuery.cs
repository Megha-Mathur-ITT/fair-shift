namespace FairShift.WebAPI.Repository.Models.RequestModels;

public class AuditLogQuery
{
    public string? Action { get; set; }
    public string? EntityType { get; set; }
    public int? ActorUserId { get; set; }
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
}
