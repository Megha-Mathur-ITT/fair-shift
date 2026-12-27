using FairShift.WebAPI.Repository.Models.RequestModels;
using FairShift.WebAPI.Repository.Models.ResponseModels;

namespace FairShift.WebAPI.Service.Services.Audit;

public interface IAuditLogService
{
    Task<IReadOnlyList<AuditLogResponse>> GetLogsAsync(AuditLogQuery query);
}
