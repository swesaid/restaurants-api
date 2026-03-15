using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Restaurants.Domain.Entities;

namespace Restaurants.Infrastructure.Persistence.Services;

internal interface IAuditProcessor
{
    List<Tuple<EntityEntry, AuditLog>> CapturePreSaveState(DbContext context);
    void CapturePostSaveState(DbContext context, List<Tuple<EntityEntry, AuditLog>> pendingAudits);
}