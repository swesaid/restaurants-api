using System.Reflection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;
using Restaurants.Infrastructure.Extensions;
using Restaurants.Infrastructure.Persistence.Services;

namespace Restaurants.Infrastructure.Persistence;

internal class RestaurantDbContext : IdentityDbContext<User, IdentityRole<int>, int>
{
    private readonly IAuditProcessor _auditProcessor;
    private bool _isAuditing = false;
    
    public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options, IAuditProcessor auditProcessor) 
        : base(options)
    {
        _auditProcessor = auditProcessor;
    }

    internal DbSet<Restaurant> Restaurants { get; init; } = null!;
    internal DbSet<Dish> Dishes { get; init; } = null!;
    internal DbSet<Category> Categories { get; init; } = null!;
    internal DbSet<Review> Reviews { get; init; } = null!;
    internal DbSet<ReviewLike> ReviewLikes { get; init; } = null!;
    internal DbSet<ReviewReply> ReviewReplies { get; init; } = null!;
    internal DbSet<ReviewRating> ReviewRatings { get; init; } = null!;
    internal DbSet<RatingCategory> RatingCategories { get; init; } = null!;
    internal DbSet<AuditLog> AuditLogs { get; init; } = null!;
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        
        builder.ApplyAuditableConfiguration();
    }
    
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        if (_isAuditing)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }

        var pendingAudits = _auditProcessor.CapturePreSaveState(this);
        
        var result = await base.SaveChangesAsync(cancellationToken);

        if (pendingAudits.Count > 0)
        {
            _isAuditing = true;
            _auditProcessor.CapturePostSaveState(this, pendingAudits);
            await base.SaveChangesAsync(cancellationToken); 
            _isAuditing = false;
        }

        return result;
    }
}