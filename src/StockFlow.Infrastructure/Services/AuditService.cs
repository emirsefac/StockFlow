using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Core.Entities;
using StockFlow.Infrastructure.Data;

namespace StockFlow.Infrastructure.Services;

/// <summary>Denetim kaydı yazan ve okuyan servis.</summary>
public class AuditService : IAuditService
{
    private readonly StockFlowDbContext _db;
    private readonly ISessionService _session;

    public AuditService(StockFlowDbContext db, ISessionService session)
    {
        _db = db;
        _session = session;
    }

    public async Task LogAsync(string action, string entityName, string? details = null)
    {
        var user = _session.Current;
        _db.AuditLogs.Add(new AuditLog
        {
            UserId = user?.Id ?? 0,
            Username = user?.Username ?? "system",
            Action = action,
            EntityName = entityName,
            Details = details
        });
        await _db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<AuditLog>> GetRecentAsync(int count = 200)
        => await _db.AuditLogs
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Take(count)
            .ToListAsync();
}
