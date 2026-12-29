namespace _7system.Application.Common.Exceptions;

/// <summary>Exception biểu thị xung đột dữ liệu (HTTP 409 Conflict).</summary>
public sealed class ConflictException(string message) : Exception(message);
