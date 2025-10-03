// Import necessary namespaces for logging and reflection
using System.Runtime.CompilerServices;
using Serilog;
using Serilog.Events;

// This file contains a custom logger wrapper that provides a clean, fluent API
// Similar to your [Redacted]Logger, this wraps Serilog's ILogger with additional functionality
// The wrapper pattern is common in enterprise applications to:
// - Provide a consistent logging interface across the application
// - Add custom context and enrichment automatically
// - Simplify common logging patterns
// - Abstract away the underlying logging library details

namespace TodoApi
{
    /// <summary>
    /// A custom logger wrapper that provides enhanced logging capabilities
    /// This follows the same pattern as your [Redacted]Logger in the main codebase
    /// </summary>
    public class TodoLogger : ITodoLogger
    {
        // Private field to hold the underlying Serilog logger
        // This is the actual logger that does the work
        private readonly Serilog.ILogger _log;

    // #region Constructors
    // 
    // #region is a C# preprocessor directive that creates collapsible sections in your code
    // It's purely for organization and readability - it doesn't affect the compiled code
    // 
    // Why use #region?
    // - Organize large classes into logical sections
    // - Make code more readable and navigable
    // - Collapse sections you're not working on
    // - Group related methods together
    // 
    // Common region names:
    // - #region Constructors
    // - #region Properties
    // - #region Methods
    // - #region Event Handlers
    // - #region Private Methods
    // - #region IDisposable Implementation
    //
    // In Visual Studio, you can collapse/expand regions with the +/- buttons
    // This is similar to code folding in other IDEs like VS Code or IntelliJ
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the TodoLogger class
    /// </summary>
    /// <param name="type">The type to use for context (usually the calling class)</param>
    public TodoLogger(Type type)
        : this(Log.ForContext(type)) { }

    /// <summary>
    /// Private constructor that takes a Serilog logger instance
    /// This is used internally for creating new instances with additional context
    /// </summary>
    /// <param name="log">The Serilog logger instance to wrap</param>
    private TodoLogger(Serilog.ILogger log)
    {
        _log = log;
    }

    #endregion

    // #region Context Methods
    // 
    // This region contains methods that modify the logger's context
    // Context methods return new logger instances rather than modifying the current one
    // This follows the immutable pattern - each method call creates a new logger
    // with additional context, leaving the original logger unchanged
    #region Context Methods

    /// <summary>
    /// Creates a new logger with additional context about the calling location
    /// This is the equivalent of your [Redacted]Logger.Here() method
    /// </summary>
    /// <param name="memberName">Automatically populated with the calling method name</param>
    /// <param name="sourceFilePath">Automatically populated with the source file path</param>
    /// <param name="sourceLineNumber">Automatically populated with the line number</param>
    /// <returns>A new TodoLogger instance with enriched context</returns>
    public ITodoLogger Here(
        [CallerMemberName] string memberName = "",
        [CallerFilePath] string sourceFilePath = "",
        [CallerLineNumber] int sourceLineNumber = 0
    )
    {
        // Extract just the filename from the full path
        var srcFile = Path.GetFileName(sourceFilePath);
        
        // Create a location string in the format "filename:method@line"
        var here = $"{srcFile}:{memberName}@{sourceLineNumber}";

        // Create a new logger with enriched context
        // The 'true' parameter means the context will be destructured (serialized as JSON)
        return new TodoLogger(
            _log.ForContext(
                "source",
                new
                {
                    here,
                    memberName,
                    filePath = sourceFilePath,
                    line = sourceLineNumber,
                },
                true
            )
        );
    }

    /// <summary>
    /// Creates a new logger with additional custom properties
    /// This allows you to add structured data to all subsequent log messages
    /// </summary>
    /// <param name="property">The property name</param>
    /// <param name="value">The property value</param>
    /// <returns>A new TodoLogger instance with the additional property</returns>
    public ITodoLogger With(string property, object? value)
    {
        return new TodoLogger(_log.ForContext(property, value, true));
    }

    #endregion

    // #region Logging Methods
    //
    // This region contains all the public logging methods
    // These are the methods that users of the logger will call directly
    // Each method corresponds to a different log level (Debug, Information, Warning, Error)
    // and each has an overload that accepts an exception
    //
    // Log levels hierarchy (from least to most severe):
    // - Debug: Detailed information for diagnosing problems
    // - Information: General information about program execution
    // - Warning: Something unexpected happened, but the program can continue
    // - Error: Something failed, but the program can continue
    // - Fatal: Something failed and the program cannot continue
    #region Logging Methods

    /// <summary>
    /// Writes a debug message
    /// </summary>
    /// <param name="message">The message to log</param>
    /// <param name="details">Optional structured details object</param>
    public void Debug(string message, object? details = null)
    {
        Write(LogEventLevel.Debug, null, message, details);
    }

    /// <summary>
    /// Writes a debug message with an exception
    /// </summary>
    /// <param name="ex">The exception to log</param>
    /// <param name="message">The message to log</param>
    /// <param name="details">Optional structured details object</param>
    public void Debug(Exception ex, string message, object? details = null)
    {
        Write(LogEventLevel.Debug, ex, message, details);
    }

    /// <summary>
    /// Writes an information message
    /// </summary>
    /// <param name="message">The message to log</param>
    /// <param name="details">Optional structured details object</param>
    public void Information(string message, object? details = null)
    {
        Write(LogEventLevel.Information, null, message, details);
    }

    /// <summary>
    /// Writes an information message with an exception
    /// </summary>
    /// <param name="ex">The exception to log</param>
    /// <param name="message">The message to log</param>
    /// <param name="details">Optional structured details object</param>
    public void Information(Exception ex, string message, object? details = null)
    {
        Write(LogEventLevel.Information, ex, message, details);
    }

    /// <summary>
    /// Writes a warning message
    /// </summary>
    /// <param name="message">The message to log</param>
    /// <param name="details">Optional structured details object</param>
    public void Warning(string message, object? details = null)
    {
        Write(LogEventLevel.Warning, null, message, details);
    }

    /// <summary>
    /// Writes a warning message with an exception
    /// </summary>
    /// <param name="ex">The exception to log</param>
    /// <param name="message">The message to log</param>
    /// <param name="details">Optional structured details object</param>
    public void Warning(Exception ex, string message, object? details = null)
    {
        Write(LogEventLevel.Warning, ex, message, details);
    }

    /// <summary>
    /// Writes an error message
    /// </summary>
    /// <param name="message">The message to log</param>
    /// <param name="details">Optional structured details object</param>
    public void Error(string message, object? details = null)
    {
        Write(LogEventLevel.Error, null, message, details);
    }

    /// <summary>
    /// Writes an error message with an exception
    /// </summary>
    /// <param name="ex">The exception to log</param>
    /// <param name="message">The message to log</param>
    /// <param name="details">Optional structured details object</param>
    public void Error(Exception ex, string message, object? details = null)
    {
        Write(LogEventLevel.Error, ex, message, details);
    }

    #endregion

    // #region Base Writer
    //
    // This region contains the core logging implementation
    // All the public logging methods (Debug, Information, etc.) delegate to this method
    // This centralizes the actual logging logic and makes it easier to maintain
    //
    // Why have a separate Write method?
    // - Single responsibility: All logging logic in one place
    // - DRY principle: Don't repeat the same code in every method
    // - Easy to modify: Change logging behavior in one place
    // - Consistent behavior: All log levels work the same way
    #region Base Writer

    /// <summary>
    /// The core logging method that all other methods use
    /// This handles the actual writing to the underlying Serilog logger
    /// </summary>
    /// <param name="level">The log level</param>
    /// <param name="exception">Optional exception to log</param>
    /// <param name="message">The message to log</param>
    /// <param name="details">Optional structured details object</param>
    public void Write(
        LogEventLevel level,
        Exception? exception,
        string message,
        object? details = null
    )
    {
        var log = _log;
        
        // If details are provided, add them as structured context
        if (details != null)
        {
            log = log.ForContext("details", details, true);
        }

        // Write the log message using the underlying Serilog logger
        log.Write(level, exception, message);
    }

    #endregion
    }

    /// <summary>
    /// Generic version of TodoLogger that automatically uses the specified type for context
    /// This is similar to your [Redacted]Logger<T> pattern
    /// </summary>
    /// <typeparam name="T">The type to use for context</typeparam>
    public class TodoLogger<T> : TodoLogger, ITodoLogger<T>
    {
        /// <summary>
        /// Initializes a new instance of the TodoLogger<T> class
        /// </summary>
        public TodoLogger()
            : base(typeof(T)) { }
    }
}
