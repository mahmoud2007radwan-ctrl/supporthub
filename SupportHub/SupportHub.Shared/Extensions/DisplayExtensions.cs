using System.Text.RegularExpressions;

namespace SupportHub.Shared.Extensions;

public static class DisplayExtensions
{
    /// <summary>InProgress → "In Progress"</summary>
    public static string ToDisplayName(this Enum value) =>
        Regex.Replace(value.ToString(), "(?<!^)([A-Z])", " $1");

    public static string ToDisplayDate(this DateTime utc) =>
        DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime().ToString("MMM d, yyyy HH:mm");
}
