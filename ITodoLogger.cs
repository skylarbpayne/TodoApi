// Import necessary namespaces for logging and reflection
using System.Runtime.CompilerServices;
using Serilog.Events;

// This file contains the interfaces for the TodoLogger system
// Interfaces define contracts that classes must implement
// They're similar to TypeScript interfaces or abstract base classes in Python
// 
// Why use interfaces?
// - Define a contract that multiple classes can implement
// - Enable dependency injection and testing
// - Provide abstraction over implementation details
// - Allow for easy swapping of implementations

namespace TodoApi
{
    /// <summary>
    /// Interface for the TodoLogger
    /// This defines the contract that the logger must implement
    /// 
    /// An interface is like a blueprint that says "any class implementing this interface
    /// must have these methods with these signatures"
    /// 
    /// This is similar to:
    /// - TypeScript interfaces
    /// - Python's ABC (Abstract Base Classes)
    /// - Java interfaces
    /// - C++ pure virtual classes
    /// </summary>
    public interface ITodoLogger
    {
        /// <summary>
        /// Creates a new logger with additional context about the calling location
        /// </summary>
        /// <param name="memberName">Automatically populated with the calling method name</param>
        /// <param name="sourceFilePath">Automatically populated with the source file path</param>
        /// <param name="sourceLineNumber">Automatically populated with the line number</param>
        /// <returns>A new logger instance with enriched context</returns>
        ITodoLogger Here([CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0);

        /// <summary>
        /// Creates a new logger with additional custom properties
        /// </summary>
        /// <param name="property">The property name</param>
        /// <param name="value">The property value</param>
        /// <returns>A new logger instance with the additional property</returns>
        ITodoLogger With(string property, object? value);

        /// <summary>
        /// Writes a debug message
        /// </summary>
        /// <param name="message">The message to log</param>
        /// <param name="details">Optional structured details object</param>
        void Debug(string message, object? details = null);

        /// <summary>
        /// Writes a debug message with an exception
        /// </summary>
        /// <param name="ex">The exception to log</param>
        /// <param name="message">The message to log</param>
        /// <param name="details">Optional structured details object</param>
        void Debug(Exception ex, string message, object? details = null);

        /// <summary>
        /// Writes an information message
        /// </summary>
        /// <param name="message">The message to log</param>
        /// <param name="details">Optional structured details object</param>
        void Information(string message, object? details = null);

        /// <summary>
        /// Writes an information message with an exception
        /// </summary>
        /// <param name="ex">The exception to log</param>
        /// <param name="message">The message to log</param>
        /// <param name="details">Optional structured details object</param>
        void Information(Exception ex, string message, object? details = null);

        /// <summary>
        /// Writes a warning message
        /// </summary>
        /// <param name="message">The message to log</param>
        /// <param name="details">Optional structured details object</param>
        void Warning(string message, object? details = null);

        /// <summary>
        /// Writes a warning message with an exception
        /// </summary>
        /// <param name="ex">The exception to log</param>
        /// <param name="message">The message to log</param>
        /// <param name="details">Optional structured details object</param>
        void Warning(Exception ex, string message, object? details = null);

        /// <summary>
        /// Writes an error message
        /// </summary>
        /// <param name="message">The message to log</param>
        /// <param name="details">Optional structured details object</param>
        void Error(string message, object? details = null);

        /// <summary>
        /// Writes an error message with an exception
        /// </summary>
        /// <param name="ex">The exception to log</param>
        /// <param name="message">The message to log</param>
        /// <param name="details">Optional structured details object</param>
        void Error(Exception ex, string message, object? details = null);

        /// <summary>
        /// The core logging method that all other methods use
        /// </summary>
        /// <param name="level">The log level</param>
        /// <param name="exception">Optional exception to log</param>
        /// <param name="message">The message to log</param>
        /// <param name="details">Optional structured details object</param>
        void Write(LogEventLevel level, Exception? exception, string message, object? details = null);
    }

    /// <summary>
    /// Generic interface for the TodoLogger
    /// 
    /// This is a generic interface that extends the base ITodoLogger
    /// The generic type parameter T is used to provide automatic context
    /// about which class the logger is being used in
    /// 
    /// Generic interfaces are similar to:
    /// - TypeScript generic interfaces: interface ILogger<T>
    /// - Python generic types: from typing import Generic, TypeVar
    /// - Java generic interfaces: interface ILogger<T>
    /// </summary>
    /// <typeparam name="T">The type to use for context</typeparam>
    public interface ITodoLogger<T> : ITodoLogger
    {
        // This interface doesn't add any new methods
        // It just provides a generic type parameter for better type safety
        // The implementation will automatically use type T for context
    }
}
