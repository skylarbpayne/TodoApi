using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TodoApi.Models;

/// <summary>
/// Represents a todo item in the system, tracking tasks with completion status
/// and timestamps for creation and updates.
/// 
/// This follows the Entity Framework Core pattern used in enterprise applications:
/// - Entity class represents the database table
/// - Attributes define validation rules and JSON serialization behavior
/// - Navigation properties for related entities (if any)
/// - Inherits from a base entity class for common fields (Id, CreatedAt, UpdatedAt)
/// </summary>
[EntityTypeConfiguration(typeof(TodoConfig))]
public class Todo : BaseEntity
{
    /// <summary>
    /// Gets or sets the name or title of the todo item.
    /// This is the main content that describes what needs to be done.
    /// </summary>
    /// <example>Learn C# Entity Framework</example>
    [MaxLength(500)]
    [Required]
    public required string Name { get; set; }

    /// <summary>
    /// Gets or sets a detailed description of the todo item.
    /// This provides additional context about what needs to be done.
    /// </summary>
    /// <example>Study Entity Framework Core patterns, create models, configure relationships</example>
    [MaxLength(2000)]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets whether this todo item has been completed.
    /// Defaults to false when created.
    /// </summary>
    public bool IsComplete { get; set; } = false;

    /// <summary>
    /// Gets or sets the priority level of this todo item.
    /// Higher numbers indicate higher priority.
    /// </summary>
    /// <example>1 = Low, 2 = Medium, 3 = High, 4 = Critical</example>
    [Range(1, 4)]
    public int Priority { get; set; } = 2; // Default to Medium priority

    /// <summary>
    /// Gets or sets the category or tag for this todo item.
    /// This helps organize todos by type or project.
    /// </summary>
    /// <example>Work, Personal, Learning, Shopping</example>
    [MaxLength(100)]
    public string? Category { get; set; }

    /// <summary>
    /// Gets or sets the due date for this todo item.
    /// If null, the todo has no specific deadline.
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Gets or sets the actual completion date when this todo was marked as complete.
    /// This is automatically set when IsComplete changes from false to true.
    /// </summary>
    public DateTime? CompletedAt { get; set; }
}

/// <summary>
/// Base entity class that provides common fields for all entities.
/// This follows the pattern of having a base class for shared properties
/// like Id, CreatedAt, UpdatedAt, etc.
/// 
/// In a real application, this would typically be in a shared library
/// and might include additional fields like CreatedBy, UpdatedBy, etc.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Gets or sets the unique identifier for this entity.
    /// This is the primary key in the database.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the timestamp when this entity was created.
    /// This is automatically set when the entity is first saved.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the timestamp when this entity was last updated.
    /// This is automatically updated whenever the entity is modified.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Configures the Todo entity for Entity Framework Core.
/// This class defines how the Todo entity maps to the database table,
/// including table name, column types, constraints, and relationships.
/// 
/// Why use a separate configuration class?
/// - Keeps entity class clean and focused on business logic
/// - Allows complex database mappings without cluttering the entity
/// - Follows the Single Responsibility Principle
/// - Makes it easier to test database configuration separately
/// </summary>
public class TodoConfig : IEntityTypeConfiguration<Todo>
{
    /// <summary>
    /// Configures the Todo entity mapping for Entity Framework Core.
    /// This method is called by Entity Framework during model building
    /// to set up the database schema.
    /// </summary>
    /// <param name="builder">The entity type builder used to configure the Todo entity.</param>
    public void Configure(EntityTypeBuilder<Todo> builder)
    {
        // Configure the primary key
        builder.HasKey(t => t.Id);

        // Configure the Id property to be auto-generated
        builder.Property(t => t.Id)
            .ValueGeneratedOnAdd();

        // Configure the Name property
        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(500);

        // Configure the Description property
        builder.Property(t => t.Description)
            .HasMaxLength(2000);

        // Configure the IsComplete property
        builder.Property(t => t.IsComplete)
            .IsRequired();

        // Configure the Priority property
        builder.Property(t => t.Priority)
            .IsRequired();

        // Configure the Category property
        builder.Property(t => t.Category)
            .HasMaxLength(100);

        // Configure indexes for better query performance
        builder.HasIndex(t => t.IsComplete);
        builder.HasIndex(t => t.Category);
        builder.HasIndex(t => t.DueDate);
        builder.HasIndex(t => new { t.IsComplete, t.Category });
    }
}
