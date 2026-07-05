using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restaurants.Domain.Entities;

namespace Restaurants.Infrastructure.Persistence.Configurations;

internal class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.Property(a => a.Id)
               .ValueGeneratedOnAdd();

        builder.Property(a => a.EntityName).HasMaxLength(100).IsUnicode(false);
        builder.Property(a => a.EntityId).HasMaxLength(50).IsUnicode(false);
        builder.Property(a => a.Action).HasMaxLength(20).IsUnicode(false);
    }
}