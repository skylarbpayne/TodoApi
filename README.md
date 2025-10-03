# Todo API

A simple and well-documented REST API built with ASP.NET Core 10, Entity Framework Core, and Serilog for managing todo items. This project demonstrates modern C# development practices including dependency injection, structured logging, and clean architecture patterns.

## 🚀 Features

- **RESTful API** - Full CRUD operations for todo management
- **Entity Framework Core** - In-memory database with code-first approach
- **Structured Logging** - Comprehensive logging with Serilog (console + file)
- **OpenAPI/Swagger** - Auto-generated API documentation
- **Input Validation** - Data annotations and model validation
- **Filtering & Sorting** - Query parameters for flexible data retrieval
- **Clean Architecture** - Well-organized code with separation of concerns

## 📋 API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/todo` | Get all todos (with optional filtering and sorting) |
| `GET` | `/todo/{id}` | Get a specific todo by ID |
| `POST` | `/todo` | Create a new todo |
| `PUT` | `/todo/{id}` | Update an existing todo |
| `DELETE` | `/todo/{id}` | Delete a todo |
| `GET` | `/debug/controllers` | Debug endpoint to list registered controllers |

## 🛠️ Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Git (for version control)

## 🏃‍♂️ Quick Start

### 1. Clone the Repository
```bash
git clone <your-repo-url>
cd learncsharp/TodoApi
```

### 2. Restore Dependencies
```bash
dotnet restore
```

### 3. Run the Application
```bash
dotnet run
```

The API will be available at:
- **HTTP**: `http://localhost:5274`
- **HTTPS**: `https://localhost:7254`

### 4. View API Documentation
Open your browser and navigate to:
- **OpenAPI JSON**: `http://localhost:5274/openapi/v1.json`
- **Swagger UI**: Available in development mode

## 📊 Data Model

The `Todo` entity includes the following properties:

```csharp
public class Todo : BaseEntity
{
    public required string Name { get; set; }           // Todo title (required, max 500 chars)
    public string? Description { get; set; }            // Detailed description (max 2000 chars)
    public bool IsComplete { get; set; } = false;       // Completion status
    public int Priority { get; set; } = 2;              // Priority level (1-4)
    public string? Category { get; set; }               // Category/tag (max 100 chars)
    public DateTime? DueDate { get; set; }              // Optional due date
    public DateTime? CompletedAt { get; set; }          // Completion timestamp
}

public abstract class BaseEntity
{
    public int Id { get; set; }                         // Auto-generated primary key
    public DateTime CreatedAt { get; set; }             // Creation timestamp
    public DateTime UpdatedAt { get; set; }             // Last update timestamp
}
```

## 🧪 Testing the API

### Get All Todos
```bash
# Get all todos
curl -X GET "http://localhost:5274/todo"

# Filter by completion status
curl -X GET "http://localhost:5274/todo?isComplete=false"

# Filter by category
curl -X GET "http://localhost:5274/todo?category=Work"

# Sort by priority (ascending)
curl -X GET "http://localhost:5274/todo?sortBy=priority&sortOrder=asc"

# Combine filters and sorting
curl -X GET "http://localhost:5274/todo?isComplete=false&category=Learning&sortBy=dueDate&sortOrder=asc"
```

### Get a Specific Todo
```bash
curl -X GET "http://localhost:5274/todo/1"
```

### Create a New Todo
```bash
curl -X POST "http://localhost:5274/todo" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Learn ASP.NET Core",
    "description": "Study web API development with .NET",
    "priority": 3,
    "category": "Learning",
    "dueDate": "2024-12-31T23:59:59Z"
  }'
```

### Update an Existing Todo
```bash
curl -X PUT "http://localhost:5274/todo/1" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Learn ASP.NET Core - Updated",
    "description": "Study web API development with .NET and Entity Framework",
    "priority": 4,
    "category": "Learning",
    "dueDate": "2024-12-31T23:59:59Z",
    "isComplete": true
  }'
```

### Delete a Todo
```bash
curl -X DELETE "http://localhost:5274/todo/1"
```

### Debug Endpoint
```bash
curl -X GET "http://localhost:5274/debug/controllers"
```

## 🔧 Development

### Project Structure
```
TodoApi/
├── Controllers/
│   └── TodoController.cs          # API endpoints
├── Data/
│   └── TodoDbContext.cs           # Entity Framework context
├── Models/
│   └── Todo.cs                    # Data models and configurations
├── Services/                      # (Future service layer)
├── Properties/
│   └── launchSettings.json        # Development configuration
├── Program.cs                     # Application entry point
└── TodoApi.csproj                # Project dependencies
```

### Key Dependencies
- **Microsoft.AspNetCore.OpenApi** - OpenAPI/Swagger support
- **Microsoft.EntityFrameworkCore.InMemory** - In-memory database provider
- **Serilog.AspNetCore** - Structured logging framework
- **Serilog.Sinks.Console** - Console logging output
- **Serilog.Sinks.File** - File logging output

### Logging
The application uses Serilog for structured logging with:
- **Console Output** - Human-readable logs during development
- **File Output** - JSON-formatted logs in `logs/app.log`
- **Log Rotation** - Daily log files with 7-day retention
- **Enrichment** - Machine name, thread ID, and custom properties

Log files are located in the `logs/` directory and follow the pattern `appYYYYMMDD.log`.

## 🚀 Deployment

### Production Considerations
1. **Database**: Replace InMemory provider with SQL Server, PostgreSQL, or MySQL
2. **Logging**: Configure appropriate log levels and outputs
3. **Security**: Add authentication and authorization
4. **Configuration**: Use environment-specific settings
5. **Monitoring**: Add health checks and metrics

### Environment Variables
```bash
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=https://+:443;http://+:80
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- [ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/) - Web framework
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/) - ORM
- [Serilog](https://serilog.net/) - Structured logging
- [OpenAPI](https://swagger.io/specification/) - API documentation standard

---

**Happy Coding! 🎉**

For questions or support, please open an issue in the repository.
