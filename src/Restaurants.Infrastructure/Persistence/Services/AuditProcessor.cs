using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Restaurants.Application.Users;
using Restaurants.Domain.Entities;

namespace Restaurants.Infrastructure.Persistence.Services;

internal class AuditProcessor : IAuditProcessor
{
    private readonly IUserContext _userContext;

    public AuditProcessor(IUserContext userContext)
    {
        _userContext = userContext;
    }
    
    public List<Tuple<EntityEntry, AuditLog>> CapturePreSaveState(DbContext context)
    {
        var pendingAddedAudits = new List<Tuple<EntityEntry, AuditLog>>();
        var now = DateTimeOffset.UtcNow;
        var userId = _userContext.UserId;

        var entries = context.ChangeTracker.Entries().ToList();

        foreach (var entry in entries)
        {
            if (entry.Entity is AuditLog || entry.State == EntityState.Detached || entry.State == EntityState.Unchanged)
            {
                continue;
            }
            
            var action = entry.State.ToString();

            if (entry.Entity is IAuditable auditable)
            {
                if (entry.State == EntityState.Added)
                { 
                    auditable.CreatedAt = now;
                }
                else if (entry.State == EntityState.Modified)
                {
                    auditable.UpdatedAt = now;
                }
            }

            if (entry.Entity is ISoftDeletable softDeletable && entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                softDeletable.RemovedAt = now;
                action = "SoftDeleted";
            }

            var auditLog = CreateAuditLog(entry, userId, now, action);

            if (entry.State == EntityState.Added)
            {
                pendingAddedAudits.Add(new Tuple<EntityEntry, AuditLog>(entry, auditLog));
            }
            else
            {
                context.Set<AuditLog>().Add(auditLog);
            }
        }

        return pendingAddedAudits;
    }

    public void CapturePostSaveState(DbContext context, List<Tuple<EntityEntry, AuditLog>> pendingAudits)
    {
        foreach (var tuple in pendingAudits)
        {
            var entry = tuple.Item1;
            var auditLog = tuple.Item2;

            SetAuditEntityId(entry, auditLog);

            context.Set<AuditLog>().Add(auditLog);
        }
    }

    private static AuditLog CreateAuditLog(EntityEntry entry, int? userId, DateTimeOffset now, string action)
    {
        var auditLog = new AuditLog
        {
            UserId = userId,
            EntityName = entry.Metadata.GetTableName() ?? entry.Entity.GetType().Name,
            Action = action,
            Timestamp = now
        };

        SetAuditEntityId(entry, auditLog);

        var oldValues = new Dictionary<string, object?>();
        var newValues = new Dictionary<string, object?>();
        var changedColumns = new List<string>();

        foreach (var property in entry.Properties)
        {
            var propertyName = property.Metadata.Name;
            
            switch (entry.State)
            {
                case EntityState.Added:
                    newValues[propertyName] = property.CurrentValue;
                    break;
                case EntityState.Deleted:
                    oldValues[propertyName] = property.OriginalValue;
                    break;
                case EntityState.Modified:
                    if (property.IsModified)
                    {
                        oldValues[propertyName] = property.OriginalValue;
                        newValues[propertyName] = property.CurrentValue;
                        changedColumns.Add(propertyName);
                    }
                    break;
            }
        }

        auditLog.OldValues = oldValues.Count > 0 ? JsonSerializer.Serialize(oldValues) : null;
        auditLog.NewValues = newValues.Count > 0 ? JsonSerializer.Serialize(newValues) : null;
        auditLog.ChangedColumns = changedColumns.Count > 0 ? JsonSerializer.Serialize(changedColumns) : null;

        return auditLog;
    }

    private static void SetAuditEntityId(EntityEntry entry, AuditLog auditLog)
    {
        var primaryKeys = entry.Properties.Where(p => p.Metadata.IsPrimaryKey())
                                          .ToList();
        if (primaryKeys.Count > 1)
        {
            auditLog.EntityId = string.Join(",", primaryKeys.Select(p => $"{p.Metadata.Name}={p.CurrentValue}"));
            return;
        }
        auditLog.EntityId = primaryKeys.FirstOrDefault()?.CurrentValue?.ToString() ?? "Unknown";
    }
}