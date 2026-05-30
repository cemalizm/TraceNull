namespace TraceNull.Configuration;

/// <summary>
/// Minimal input validation helpers.
/// No external dependencies — pure static methods.
/// </summary>
internal static class Guard
{
    /// <summary>Ensures a numeric value is strictly positive.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when value is zero or negative.</exception>
    public static double Positive(double value, string paramName) =>
        value > 0
            ? value
            : throw new ArgumentOutOfRangeException(
                paramName, value, $"{paramName} must be a positive number greater than zero.");

    /// <summary>Ensures a string is non-null and non-whitespace.</summary>
    /// <exception cref="ArgumentException">Thrown when value is null, empty, or whitespace.</exception>
    public static string NotEmpty(string value, string paramName) =>
        !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException($"{paramName} cannot be null, empty, or whitespace.", paramName);
}
