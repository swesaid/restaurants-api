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
    
    /// <summary>
    /// A re-entrancy guard that prevents infinite loops during the post-save audit logging phase.
    /// </summary>
    /// <remarks>
    /// Do not remove this flag. When the post-save step inserts completed <see cref="AuditLog"/> 
    /// records into the database, it must call base.SaveChangesAsync(). Without this flag, 
    /// any other registered domain events or interceptors might trigger, re-entering our overridden 
    /// SaveChangesAsync and attempting to create an audit log FOR the new audit log, resulting in a StackOverflow.
    /// </remarks>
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
    
    /// <summary>
    /// Overrides the default EF Core save mechanism to inject a 3-step audit logging pipeline.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The number of state entries written to the database.</returns>
    /// <remarks>
    /// Execution Flow:
    /// 1. Pre-Save: Pauses EF Core execution to inspect the ChangeTracker. Automatically applies timestamps, 
    ///    hijacks soft-deletes, and creates pending AuditLog payloads.
    /// 2. Save: Calls the underlying database to execute SQL INSERT/UPDATE/DELETE. This generates new Primary Keys.
    /// 3. Post-Save: Attach the newly generated IDs to the pending AuditLogs from step 2 and run a second save to store them. 
    /// </remarks>
    
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // RE-ENTRANCY GUARD: If we are already in the middle of saving audit logs from Step 3 below, 
        // bypass interception and just execute the SQL. This prevents infinite loops.
        
        if (_isAuditing)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        
        // STEP 1: PRE-SAVE (The Interception)
        // Pause EF Core. Evaluate all changes, apply timestamps, handle soft deletes,
        // and prepare AuditLog records. 'pendingAudits' holds new entities (INSERTs) waiting for an ID.
        
        var pendingAudits = _auditProcessor.CapturePreSaveState(this);
        
        // STEP 2: PRIMARY SAVE (SQL Execution)
        // Send the real INSERT/UPDATE/DELETE statements to the database.
        // This is the exact moment SQL Server generates new Primary Keys for inserted rows.
        
        var result = await base.SaveChangesAsync(cancellationToken);
    
        // STEP 3: POST-SAVE (Audit Log Finalization)
        // If we had brand-new entities (INSERTs), their AuditLogs were waiting for the database to generate IDs.
        
        if (pendingAudits.Count > 0)
        {
            // Prevent other interceptors or domain events triggered by the 
            // upcoming save from re-entering Step 1 and causing a StackOverflow.
            _isAuditing = true;
            
            // Extract the newly generated Primary Keys from EF Core's ChangeTracker 
            // and attach them to the waiting AuditLog records. Add the completed logs to the context.
            
            _auditProcessor.CapturePostSaveState(this, pendingAudits);
            
            // Save the completed AuditLog records to the database.
            await base.SaveChangesAsync(cancellationToken); 
            
            // Restore normal operation for the next HTTP requests.
            _isAuditing = false;
        }
    
        return result;
    }
}