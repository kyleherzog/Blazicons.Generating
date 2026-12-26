namespace Blazicons.Generating.Internals;

internal static class RegexTimeout
{
    /// <summary>
    /// Gets the maximum time a single match may take, so that a problematic pattern fails instead of hanging the build.
    /// </summary>
    internal static TimeSpan Default { get; } = TimeSpan.FromSeconds(10);
}
