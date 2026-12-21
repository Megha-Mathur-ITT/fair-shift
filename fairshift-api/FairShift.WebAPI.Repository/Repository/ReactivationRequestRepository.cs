using FairShift.WebAPI.Repository.Data;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using Microsoft.EntityFrameworkCore;

namespace FairShift.WebAPI.Repository.Repository;

internal class ReactivationRequestRepository : IReactivationRequestRepository
{
    private readonly FairShiftDbContext _dbContext;

    public ReactivationRequestRepository(FairShiftDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<ReactivationRequest?> FindWithUserByIdAsync(int requestId)
    {
        return _dbContext.ReactivationRequests
            .Include(request => request.User)
            .FirstOrDefaultAsync(request => request.Id == requestId);
    }

    public Task<bool> HasPendingRequestForUserAsync(int userId)
    {
        return _dbContext.ReactivationRequests.AnyAsync(request =>
            request.UserId == userId && request.Status == ReactivationRequestStatus.Pending);
    }

    public Task<List<ReactivationRequest>> GetByStatusWithUsersAsync(ReactivationRequestStatus status)
    {
        return _dbContext.ReactivationRequests
            .Include(request => request.User)
            .Where(request => request.Status == status)
            .OrderBy(request => request.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public void Add(ReactivationRequest request)
    {
        _dbContext.ReactivationRequests.Add(request);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
