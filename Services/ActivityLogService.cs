using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Repositories;

namespace ISMTCollegePortal.Services;

public class ActivityLogService : IActivityLogService
{
    private readonly IRepository<ActivityLog> _repository;

    public ActivityLogService(IRepository<ActivityLog> repository)
    {
        _repository = repository;
    }

    public async Task LogAsync(string? userId, string action, string? entityType = null, int? entityId = null, string? details = null, string? ipAddress = null)
    {
        await _repository.AddAsync(new ActivityLog
        {
            UserId = userId,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Details = details,
            IpAddress = ipAddress,
            CreatedAt = DateTime.UtcNow
        });
    }
}
