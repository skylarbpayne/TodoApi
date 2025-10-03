// Import the Microsoft.AspNetCore.Mvc namespace to access controller attributes
// This is similar to 'import' in TypeScript or 'from module import' in Python
using Microsoft.AspNetCore.Mvc;

// Import Entity Framework Core for database access
// Entity Framework is Microsoft's ORM (Object-Relational Mapping) framework
// It allows you to work with databases using C# objects instead of SQL
using Microsoft.EntityFrameworkCore;

// Import Serilog namespaces for structured logging
// Serilog is a popular .NET logging library that provides:
// - Structured logging (logs with properties, not just strings)
// - Multiple output formats (JSON, plain text, etc.)
// - Multiple sinks (console, file, database, etc.)
// - Better performance than traditional string-based logging
// - Rich filtering and enrichment capabilities
using Serilog;
using Serilog.Events;

// Import our data context for Entity Framework
// This gives us access to our TodoDbContext for database operations
using TodoApi.Data;
using TodoApi.Models;

// Disable compiler warnings for this file (useful during development)
#pragma warning disable

// Configure Serilog BEFORE creating the WebApplication builder
// This ensures Serilog is available from the very beginning of the application
// 
// There are two ways to configure Serilog:
// 1. Fluent API (method chaining) - what we're using here
// 2. Configuration from appsettings.json - more flexible for different environments
//
// We'll use the fluent API for explicit configuration, but you can also use:
// Log.Logger = new LoggerConfiguration()
//     .ReadFrom.Configuration(builder.Configuration)
//     .CreateLogger();
//
// This would read configuration from the "Serilog" section in appsettings.json
Log.Logger = new LoggerConfiguration()
    // Set the minimum log level - only log messages at this level or higher
    // LogLevel hierarchy: Verbose < Debug < Information < Warning < Error < Fatal
    // In production, you'd typically use Information or Warning
    .MinimumLevel.Information()
    
    // Override log levels for specific namespaces
    // This reduces noise from Microsoft and System libraries
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("System", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    
    // Add console sink - logs will appear in the console/terminal
    // This is great for development and debugging
    .WriteTo.Console(
        // Use a custom output template for better readability
        // {Timestamp:HH:mm:ss} - shows time in HH:mm:ss format
        // [{Level}] - shows log level
        // {Message:lj} - the actual log message
        // {Properties:j} - any structured properties as JSON
        outputTemplate: "{Timestamp:HH:mm:ss} [{Level}] {Message:lj}{Properties:j}{NewLine}{Exception}")
    
    // Add file sink - logs will be written to files
    // This is essential for production environments
    .WriteTo.File(
        // Path to the log file - this will create logs/app.log
        // The "logs" directory will be created automatically if it doesn't exist
        path: "logs/app.log",
        
        // Roll the log file daily - creates a new file each day
        // This prevents log files from becoming too large
        rollingInterval: RollingInterval.Day,
        
        // Keep only the last 7 days of log files
        // Older files will be automatically deleted
        retainedFileCountLimit: 7,
        
        // Use JSON format for structured logging
        // This makes it easier to parse logs with log analysis tools
        formatter: new Serilog.Formatting.Json.JsonFormatter())
    
    // Add enrichment - this adds additional context to every log message
    // Enrich.FromLogContext() - allows adding properties at runtime
    // Enrich.WithMachineName() - adds the machine name to each log
    // Enrich.WithThreadId() - adds the thread ID to each log
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithThreadId()
    
    // Create the logger instance
    .CreateLogger();

// Log application startup
// This is a common pattern to log when the application starts
Log.Information("Starting up the TodoApi application");

// Create a WebApplication builder - this is the entry point for configuring your web app
// Similar to creating an Express app in Node.js or Flask app in Python
var builder = WebApplication.CreateBuilder(args);

// Configure services that your application will use
// Services are registered in the Dependency Injection (DI) container
// Think of this like registering providers in Angular or services in NestJS

// Configure Serilog with the WebApplication builder
// This integrates Serilog with ASP.NET Core's built-in logging system
// After this, you can use both ILogger<T> (ASP.NET Core) and Log (Serilog) approaches
builder.Host.UseSerilog();

// Add OpenAPI/Swagger support for API documentation
// This automatically generates API docs that you can view in a browser
builder.Services.AddOpenApi();

// Register controller services - this tells ASP.NET Core to scan for and register controllers
// Controllers are classes with [ApiController] attribute that handle HTTP requests
// This is similar to registering route handlers in Express or view functions in Flask
builder.Services.AddControllers();

// Register Entity Framework Core with the dependency injection container
// This configures Entity Framework for database access
// InMemory provider is used for demo purposes - in production you'd use SQL Server, PostgreSQL, etc.
//
// Why use Entity Framework?
// - ORM (Object-Relational Mapping) - work with C# objects instead of SQL
// - Code First approach - define your model in C# and generate database schema
// - LINQ support - query database using C# syntax
// - Change tracking - automatically detect and save changes
// - Migrations - version control for database schema changes
// - Cross-platform - works with multiple database providers
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseInMemoryDatabase("TodoDb"));

// Build the application from the configured services
// This creates the actual WebApplication instance that will handle requests
var app = builder.Build();

// Configure the HTTP request pipeline - this is where middleware runs
// Middleware runs in order and can modify requests/responses
// Similar to middleware in Express.js or decorators in Python Flask

// Only add OpenAPI documentation in development environment
// This prevents exposing API docs in production for security
if (app.Environment.IsDevelopment())
{
    // Map OpenAPI endpoint (usually available at /openapi/v1.json)
    app.MapOpenApi();
}

// Redirect HTTP requests to HTTPS for security
// This ensures all traffic is encrypted
app.UseHttpsRedirection();

// Map all controller routes to the application
// This scans for controllers and creates HTTP endpoints based on their attributes
// Each controller method with [HttpGet], [HttpPost], etc. becomes an endpoint
app.MapControllers();

// Create a debug endpoint to discover registered controllers
// This is a minimal API endpoint (not a controller) for debugging purposes
app.MapGet("/debug/controllers", () =>
{
    // Log that the debug endpoint was called
    Log.Information("Debug controllers endpoint called");
    
    // Use reflection to find all types in the current assembly (project)
    // typeof(Program) gets the Program class type, .Assembly gets the assembly it's in
    // This is similar to inspecting modules in Python or using reflection in TypeScript
    var controllers = typeof(Program).Assembly.GetTypes()
        // Filter to only types that have the [ApiController] attribute
        // GetCustomAttributes checks if a type has a specific attribute
        .Where(t => t.GetCustomAttributes(typeof(ApiControllerAttribute), false).Length > 0)
        // Select just the name of each controller type
        .Select(t => t.Name);
    
    // Log the controllers that were found with structured logging
    // The @ symbol tells Serilog to destructure the object (serialize it as JSON)
    // This creates a structured log entry that can be easily searched and analyzed
    Log.Information("Found {ControllerCount} controllers: {@ControllerNames}", 
        controllers.Count(), controllers);
    
    // Return a formatted string with all controller names
    // string.Join is like Array.join() in JavaScript or ', '.join() in Python
    return $"Found controllers: {string.Join(", ", controllers)}";
});

// Initialize the database and seed initial data
// This is a common pattern in development to ensure the database is ready
// In production, you'd typically use migrations instead of EnsureCreated()
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
    
    // Ensure the database is created
    // This creates the database if it doesn't exist
    // In production, you'd use migrations: context.Database.Migrate()
    context.Database.EnsureCreated();
    
    // Seed some initial data if the database is empty
    // This is useful for development and testing
    if (!context.Todos.Any())
    {
        Log.Information("Seeding initial todo data");
        
        context.Todos.AddRange(
            new Todo 
            { 
                Name = "Learn C#", 
                Description = "Study C# language features and patterns", 
                Priority = 3, 
                Category = "Learning",
                DueDate = DateTime.UtcNow.AddDays(7)
            },
            new Todo 
            { 
                Name = "Build API", 
                Description = "Create REST API with Entity Framework", 
                Priority = 2, 
                Category = "Work", 
                IsComplete = true,
                CompletedAt = DateTime.UtcNow.AddDays(-1)
            },
            new Todo 
            { 
                Name = "Write Tests", 
                Description = "Add unit tests for the API endpoints", 
                Priority = 1, 
                Category = "Work",
                DueDate = DateTime.UtcNow.AddDays(3)
            },
            new Todo 
            { 
                Name = "Deploy to Production", 
                Description = "Deploy the API to production environment", 
                Priority = 4, 
                Category = "DevOps",
                DueDate = DateTime.UtcNow.AddDays(14)
            }
        );
        
        context.SaveChanges();
        Log.Information("Seeded {Count} initial todos", context.Todos.Count());
    }
}

// Start the web server and begin listening for HTTP requests
// This blocks the main thread until the application is stopped
// Similar to app.listen() in Express or app.run() in Flask
app.Run();

// This code runs when the application is shutting down
// It's important to properly close and flush the logger to ensure all logs are written
// This is especially important for file logging to prevent data loss
Log.CloseAndFlush();