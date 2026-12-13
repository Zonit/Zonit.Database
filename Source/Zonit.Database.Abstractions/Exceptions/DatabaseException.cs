namespace Zonit.Database;

/// <summary>
/// A database configuration or usage error reported by Zonit.Database.
/// </summary>
public class DatabaseException(string message) : Exception(message);
