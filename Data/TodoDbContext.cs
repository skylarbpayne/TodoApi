using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

namespace TodoApi.Data;

/// <summary>
/// Entity Framework Core database context for the Todo application.
/// 
/// This class represents the database session and provides access to all entities.
/// It follows the Unit of Work pattern where:
/// - Each context instance represents a unit of work
/// - Changes are tracked and can be saved atomically
/// - Database connections are managed automatically
/// 
/// In enterprise applications, this would typically:
/// - Inherit from a base context class with common functionality
/// - Include audit fields (CreatedBy, UpdatedBy, etc.)
/// - Have multiple DbSets for different entities
/// - Include complex relationships and configurations
/// </summary>
public class TodoDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the TodoDbContext class.
    /// </summary>
    /// <param name="options">The database context options</param>
    public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options)
    {
        // Alternative pattern: Initialize DbSets in constructor
        // This is more explicit but slightly more verbose
        // Todos = Set<Todo>();
    }

    /// <summary>
    /// Gets or sets the DbSet for Todo entities.
    /// This provides access to the todos table in the database.
    /// 
    /// DbSet<T> is Entity Framework's way of representing a database table.
    /// It provides methods for querying, adding, updating, and deleting entities.
    /// 
    /// Pattern 1: = null! (what we used)
    /// - Compile-time: C# trusts it won't be null
    /// - Runtime: EF replaces null with actual DbSet<Todo>
    /// - Performance: Slightly faster
    /// - Readability: Cleaner
    /// 
    /// Pattern 2: = Set<Todo>() (alternative)
    /// - Compile-time: C# sees method call
    /// - Runtime: Calls Set<Todo>() which returns DbSet<Todo>
    /// - Performance: Slightly slower (method call)
    /// - Readability: More explicit
    /// </summary>
    public DbSet<Todo> Todos { get; set; } = null!;

    /// <summary>
    /// Configures the model for this context.
    /// This method is called by Entity Framework during model building
    /// to set up the database schema and relationships.
    /// 
    /// In this case, we're using the IEntityTypeConfiguration<T> pattern
    /// where each entity has its own configuration class (e.g., TodoConfig).
    /// This keeps the configuration organized and maintainable.
    /// </summary>
    /// <param name="modelBuilder">The model builder used to configure the model</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations from the current assembly
        // This automatically finds and applies all classes that implement IEntityTypeConfiguration<T>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TodoDbContext).Assembly);

        // In a real application, you might also configure:
        // - Global query filters (e.g., soft deletes)
        // - Default values for common fields
        // - Audit trail configurations
        // - Multi-tenancy configurations
        // - Row-level security policies
    }

    /// <summary>
    /// Overrides the SaveChanges method to automatically update timestamps.
    /// This is a common pattern in enterprise applications to ensure
    /// CreatedAt and UpdatedAt fields are always current.
    /// 
    /// This method is called whenever SaveChanges() or SaveChangesAsync() is called.
    /// </summary>
    /// <returns>The number of state entries written to the database</returns>
    public override int SaveChanges()
    {
        UpdateTimestamps();
        return base.SaveChanges();
    }

    /// <summary>
    /// Overrides the SaveChangesAsync method to automatically update timestamps.
    /// This is the async version of SaveChanges().
    /// </summary>
    /// <param name="cancellationToken">A cancellation token</param>
    /// <returns>The number of state entries written to the database</returns>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return await base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Updates the CreatedAt and UpdatedAt timestamps for entities.
    /// This is called automatically before saving changes to the database.
    /// 
    /// This follows the pattern where:
    /// - CreatedAt is set when an entity is first added
    /// - UpdatedAt is set whenever an entity is modified
    /// - Both are set to the current UTC time
    /// </summary>
    private void UpdateTimestamps()
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    // Set CreatedAt and UpdatedAt for new entities
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;

                case EntityState.Modified:
                    // Only update UpdatedAt for modified entities
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;
            }
        }
    }
}
