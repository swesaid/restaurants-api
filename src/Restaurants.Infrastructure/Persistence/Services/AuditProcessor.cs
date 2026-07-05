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
    
    /// <inheritdoc />
    
    public List<Tuple<EntityEntry, AuditLog>> CapturePreSaveState(DbContext context)
    {
        var now = DateTimeOffset.UtcNow;
        var userId = _userContext.UserId;

        var entries = context.ChangeTracker.Entries().ToList();
        
        //Rescue the deleted entities by initializing the RemovedAt column and
        //changing the state in EF Core from "Deleted" to "Modified"
        var softDeletedEntries = RescueSoftDeletedEntities(entries, now);
        
        //Generation of the logs and initialization of the audit fields for the IAuditable entities
        return GenerateAuditLogs(context, entries, softDeletedEntries, userId, now);
    }

    /// <inheritdoc />
    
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
    
    private static HashSet<EntityEntry> RescueSoftDeletedEntities(List<EntityEntry> entries, DateTimeOffset now)
    {
        var rescuedEntries = new HashSet<EntityEntry>();
        var deletedSoftDeletables = entries.Where(e => e.State == EntityState.Deleted && e.Entity is ISoftDeletable);

        foreach (var entry in deletedSoftDeletables)
        {
            // Forcing 'Unchanged' tells EF Core to forget the deletion and mark all columns as Unchanged.
            entry.State = EntityState.Unchanged;
            
            // Updating these properties causes EF Core to automatically detect the change, 
            // and flipping the state of root entity back to 'Modified'.
            entry.Property(nameof(ISoftDeletable.RemovedAt)).CurrentValue = now;
            entry.Property(nameof(ISoftDeletable.RemovedAt)).IsModified = true;
            
            // Tag this entity so Pass 2 knows to log it as "SoftDeleted" instead of a generic update.
            rescuedEntries.Add(entry);

            // ISOLATE OWNED TYPES: EF Core cascaded the deletion to child objects (like Address). 
            // Forcing them to 'Unchanged' stops EF Core from generating destructive NULL updates on shared table columns.
            SilenceOwnedTypes(entry);
        }
        return rescuedEntries;
    }
    
    private static void SilenceOwnedTypes(EntityEntry entry)
    {
        var ownedEntries = GetOwnedEntityEntries(entry);

        foreach (var ownedEntry in ownedEntries)
        {
            ownedEntry!.State = EntityState.Unchanged;
        }
    }

    private static List<Tuple<EntityEntry, AuditLog>> GenerateAuditLogs(
        DbContext context,
        List<EntityEntry> entries,
        HashSet<EntityEntry> softDeletedEntries,
        int? userId,
        DateTimeOffset now)
    {
        var pendingAddedAudits = new List<Tuple<EntityEntry, AuditLog>>();
        
        foreach (var entry in entries)
        {
            if (ShouldSkipEntry(entry))
            {
                continue;
            }
            
            var action = DetermineAction(entry, softDeletedEntries);
            
            ApplyAuditTimestamps(entry, now, action);
            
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
    
    private static bool ShouldSkipEntry(EntityEntry entry)
    {
        /*
            Skip: Detached entities, AuditLogs, AND Owned Types (like Address).
            EF Core dumps all the entities even owned ones (e.g. Address) to this list
            We check the owned entities in order to not add them as separate entries to
            the AuditLogs table and make them part of the root (parent) entities
        */
        if (entry.Entity is AuditLog || entry.State == EntityState.Detached || entry.Metadata.IsOwned())
        {
            return true;
        }
    
        // Check for the change of the dependent owned types (Address)
        bool hasModifiedOwnedTypes = entry.References
            .Any(r => r.TargetEntry != null && 
                      r.TargetEntry.Metadata.IsOwned() && 
                      r.TargetEntry.State != EntityState.Unchanged);
    
        return entry.State == EntityState.Unchanged && !hasModifiedOwnedTypes;
    }
    
    private static string DetermineAction(EntityEntry entry, HashSet<EntityEntry> softDeletedEntries)
    {
        if (softDeletedEntries.Contains(entry))
        {
            return "SoftDeleted";
        }
        // If the parent is Unchanged but a child changed, the action is still a Modification.
        if (entry.State == EntityState.Unchanged)
        {
            return "Modified";
        }
        return entry.State.ToString();
    }

    private static void ApplyAuditTimestamps(EntityEntry entry, DateTimeOffset now, string action)
    {
        if (entry.Entity is IAuditable auditable)
        {
            if (entry.State == EntityState.Added)
            { 
                auditable.CreatedAt = now;
            }
            else if (action != "SoftDeleted")
            {
                auditable.UpdatedAt = now;
            }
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
        
        //Extract parent properties (e.g. Name, Description, HasDelivery for Restaurant)
        ExtractProperties(entry, oldValues, newValues, changedColumns);
        
        var ownedEntries = GetOwnedEntityEntries(entry);

        //Extract Child Properties (e.g., Address City) and merge them into the exact same payload.
        foreach (var ownedEntry in ownedEntries)
        {
            // Only merge the child properties if the child actually changed.
            if (ownedEntry!.State != EntityState.Unchanged)
            {
                ExtractProperties(ownedEntry, oldValues, newValues, changedColumns);
            }
        }
        
        auditLog.OldValues = oldValues.Count > 0 ? JsonSerializer.Serialize(oldValues) : null;
        auditLog.NewValues = newValues.Count > 0 ? JsonSerializer.Serialize(newValues) : null;
        auditLog.ChangedColumns = changedColumns.Count > 0 ? JsonSerializer.Serialize(changedColumns) : null;
        
        return auditLog;
    }

    private static IEnumerable<EntityEntry?> GetOwnedEntityEntries(EntityEntry entry)
    {
        return entry.References.Where(r => r.TargetEntry != null && r.TargetEntry.Metadata.IsOwned())
                               .Select(r => r.TargetEntry);
    }
    
    private static void ExtractProperties(
        EntityEntry targetEntry, 
        Dictionary<string, object?> oldDict,
        Dictionary<string, object?> newDict, 
        List<string> columns)
    {
        foreach (var property in targetEntry.Properties)
        {
            // Ignore temporary negative IDs generated before the SQL save
            if (property.IsTemporary)
            {
                continue;
            }

            var propertyName = property.Metadata.Name;
                
            switch (targetEntry.State)
            {
                case EntityState.Added:
                    newDict[propertyName] = property.CurrentValue;
                    break;
                case EntityState.Deleted:
                    oldDict[propertyName] = property.OriginalValue;
                    break;
                case EntityState.Modified:
                    if (property.IsModified && !Equals(property.OriginalValue, property.CurrentValue))
                    {
                        oldDict[propertyName] = property.OriginalValue;
                        newDict[propertyName] = property.CurrentValue;
                        columns.Add(propertyName);
                    }
                    break;
            }
        }
    }
    
    private static void SetAuditEntityId(EntityEntry entry, AuditLog auditLog)
    {
        var primaryKeys = entry.Properties.Where(p => p.Metadata.IsPrimaryKey())
                                          .ToList();
        
        // SCENARIO 1: Composite Keys (e.g., Many-to-Many junction tables).
        // Safely flattens multiple columns into a single string: "UserId=12,ReviewId=45"
        
        if (primaryKeys.Count > 1)
        {
            auditLog.EntityId = string.Join(",", primaryKeys.Select(p => $"{p.Metadata.Name}={p.CurrentValue}"));
            return;
        }
        
        // SCENARIO 2: Standard tables with a single Primary Key.
        // The "Unknown" fallback prevents NullReferenceException during 
        // the save operation if EF Core's metadata fails to resolve a key.
        
        auditLog.EntityId = primaryKeys.FirstOrDefault()?.CurrentValue?.ToString() ?? "Unknown";
    }
}