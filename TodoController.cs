using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Controllers;

/// <summary>
/// HTTP API controller for Todo operations.
/// This controller handles HTTP requests and directly accesses the database via Entity Framework.
/// 
/// This follows the Controller-Repository pattern where:
/// - Controllers handle HTTP concerns (routing, status codes, serialization)
/// - Entity Framework handles data access and business logic
/// - The controller acts as a thin layer that translates HTTP to database operations
/// 
/// Why use Entity Framework directly in controllers?
/// - Simplicity: For simple CRUD operations, no need for service layer
/// - Performance: Direct database access without extra abstraction
/// - Maintainability: Fewer layers to maintain
/// - Learning: Easier to understand the data flow
/// 
/// In larger applications, you might still want a service layer for:
/// - Complex business logic
/// - Multiple data sources
/// - Caching and performance optimization
/// - Integration with external services
/// </summary>
[ApiController]
[Route("/todo")]
public class TodoController : ControllerBase
{
    // Logger for this controller
    private static readonly TodoLogger<TodoController> Log = new();
    
    // Database context for data access
    private readonly TodoDbContext _context;

    /// <summary>
    /// Initializes a new instance of the TodoController class.
    /// The TodoDbContext is injected via dependency injection.
    /// </summary>
    /// <param name="context">The database context for data access</param>
    public TodoController(TodoDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// GET /todo - Get all todo items
    /// 
    /// This endpoint retrieves all todo items from the database.
    /// It supports optional query parameters for filtering and sorting.
    /// </summary>
    /// <param name="isComplete">Optional filter by completion status</param>
    /// <param name="category">Optional filter by category</param>
    /// <param name="sortBy">Optional sort field (name, priority, dueDate, createdAt)</param>
    /// <param name="sortOrder">Optional sort order (asc, desc)</param>
    /// <returns>List of all todo items matching the criteria</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Todo>>> Get(
        [FromQuery] bool? isComplete = null,
        [FromQuery] string? category = null,
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortOrder = "desc")
    {
        Log.Here().Information("HTTP GET all todos with filters: {Filters}", 
            new { IsComplete = isComplete, Category = category, SortBy = sortBy, SortOrder = sortOrder });

        try
        {
            // Start with base query
            var query = _context.Todos.AsQueryable();

            // Apply filters
            if (isComplete.HasValue)
            {
                query = query.Where(t => t.IsComplete == isComplete.Value);
            }

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(t => t.Category == category);
            }

            // Apply sorting
            query = sortBy.ToLower() switch
            {
                "name" => sortOrder.ToLower() == "asc" ? query.OrderBy(t => t.Name) : query.OrderByDescending(t => t.Name),
                "priority" => sortOrder.ToLower() == "asc" ? query.OrderBy(t => t.Priority) : query.OrderByDescending(t => t.Priority),
                "duedate" => sortOrder.ToLower() == "asc" ? query.OrderBy(t => t.DueDate) : query.OrderByDescending(t => t.DueDate),
                "createdat" => sortOrder.ToLower() == "asc" ? query.OrderBy(t => t.CreatedAt) : query.OrderByDescending(t => t.CreatedAt),
                _ => query.OrderByDescending(t => t.CreatedAt) // Default sort
            };

            // Execute query and return entities directly
            var todos = await query.ToListAsync();

            Log.Here().Information("Returning {Count} todos", todos.Count);
            return Ok(todos);
        }
        catch (Exception ex)
        {
            Log.Here().Error(ex, "Error getting all todos");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// GET /todo/{id} - Get a specific todo by ID
    /// 
    /// This endpoint retrieves a single todo item by its ID.
    /// Returns 404 if the todo is not found.
    /// </summary>
    /// <param name="id">The ID of the todo to retrieve</param>
    /// <returns>The todo item or 404 if not found</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<Todo>> Get(int id)
    {
        Log.Here().Information("HTTP GET todo: {Id}", id);

        try
        {
            // Find the todo by ID
            var todo = await _context.Todos.FindAsync(id);

            if (todo == null)
            {
                Log.Here().Warning("Todo not found: {Id}", id);
                return NotFound($"Todo with ID {id} not found");
            }

            Log.Here().Information("Returning todo: {Todo}", new { Id = todo.Id, Name = todo.Name });
            return Ok(todo);
        }
        catch (Exception ex)
        {
            Log.Here().Error(ex, "Error getting todo: {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// POST /todo - Create a new todo item
    /// 
    /// This endpoint creates a new todo item in the database.
    /// The ID is auto-generated, and timestamps are set automatically.
    /// </summary>
    /// <param name="todo">The todo to create</param>
    /// <returns>The created todo item with generated ID and timestamps</returns>
    [HttpPost]
    public async Task<ActionResult<Todo>> Post(Todo todo)
    {
        Log.Here().Information("HTTP POST create todo: {Todo}", new { Name = todo.Name, Priority = todo.Priority });

        try
        {
            // Ensure new todos are incomplete
            todo.IsComplete = false;
            todo.Id = 0; // Let EF generate the ID

            // Add to database
            _context.Todos.Add(todo);
            await _context.SaveChangesAsync();

            Log.Here().Information("Created todo: {Todo}", new { Id = todo.Id, Name = todo.Name });
            return CreatedAtAction(nameof(Get), new { id = todo.Id }, todo);
        }
        catch (Exception ex)
        {
            Log.Here().Error(ex, "Error creating todo");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// PUT /todo/{id} - Update an existing todo item
    /// 
    /// This endpoint updates an existing todo item.
    /// The entire todo object is replaced with the provided one.
    /// </summary>
    /// <param name="id">The ID of the todo to update</param>
    /// <param name="todo">The updated todo</param>
    /// <returns>The updated todo item or 404 if not found</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<Todo>> Put(int id, Todo todo)
    {
        Log.Here().Information("HTTP PUT update todo: {Id}, {Todo}", new { Id = id, Name = todo.Name });

        try
        {
            // Find the existing todo by ID
            var existingTodo = await _context.Todos.FindAsync(id);

            if (existingTodo == null)
            {
                Log.Here().Warning("Todo not found for update: {Id}", id);
                return NotFound($"Todo with ID {id} not found");
            }

            // Update the existing todo with new values
            existingTodo.Name = todo.Name;
            existingTodo.Description = todo.Description;
            existingTodo.Priority = todo.Priority;
            existingTodo.Category = todo.Category;
            existingTodo.DueDate = todo.DueDate;
            
            // Handle completion status
            var wasComplete = existingTodo.IsComplete;
            existingTodo.IsComplete = todo.IsComplete;
            
            // Set CompletedAt if marking as complete
            if (!wasComplete && existingTodo.IsComplete)
            {
                existingTodo.CompletedAt = DateTime.UtcNow;
            }
            // Clear CompletedAt if marking as incomplete
            else if (wasComplete && !existingTodo.IsComplete)
            {
                existingTodo.CompletedAt = null;
            }

            // Save changes
            await _context.SaveChangesAsync();

            Log.Here().Information("Updated todo: {Todo}", new { Id = existingTodo.Id, Name = existingTodo.Name });
            return Ok(existingTodo);
        }
        catch (Exception ex)
        {
            Log.Here().Error(ex, "Error updating todo: {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// DELETE /todo/{id} - Delete a todo item by ID
    /// 
    /// This endpoint permanently deletes a todo item from the database.
    /// Returns 204 No Content if successful, 404 if not found.
    /// </summary>
    /// <param name="id">The ID of the todo to delete</param>
    /// <returns>204 No Content if successful, 404 if not found</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        Log.Here().Information("HTTP DELETE todo: {Id}", id);

        try
        {
            // Find the todo by ID
            var todo = await _context.Todos.FindAsync(id);

            if (todo == null)
            {
                Log.Here().Warning("Todo not found for deletion: {Id}", id);
                return NotFound($"Todo with ID {id} not found");
            }

            // Remove from database
            _context.Todos.Remove(todo);
            await _context.SaveChangesAsync();

            Log.Here().Information("Deleted todo: {Id}", id);
            return NoContent(); // 204 No Content - standard for successful DELETE
        }
        catch (Exception ex)
        {
            Log.Here().Error(ex, "Error deleting todo: {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }
}