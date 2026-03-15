using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;

namespace Restaurants.Infrastructure.Extensions;

internal static class ModelBuilderExtensions
{
    internal static void ApplyAuditableConfiguration(this ModelBuilder builder)
    {
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (typeof(IAuditable).IsAssignableFrom(entityType.ClrType))
            {
                builder.Entity(entityType.ClrType)
                    .Property(nameof(IAuditable.CreatedAt))
                    .HasDefaultValueSql("SYSUTCDATETIME()");
            }
        }
    }
}