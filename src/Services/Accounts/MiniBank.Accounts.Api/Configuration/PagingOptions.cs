using System.ComponentModel.DataAnnotations;

namespace MiniBank.Accounts.Api.Configuration;

/// <summary>
/// Paging settings for list endpoints, bound from the "Paging" config section.
/// </summary>
public sealed class PagingOptions
{
    public const string SectionName = "Paging";

    /// <summary>
    /// Hard upper limit for <c>?size=</c>. A business rule, not configuration:
    /// requests above it get a 400, so it is a constant rather than a setting.
    /// </summary>
    public const int MaxPageSize = 50;

    /// <summary>
    /// Page size used when the client omits <c>?size=</c>.
    /// No default in code: if the setting is missing it stays 0, fails
    /// validation and the app refuses to start.
    /// </summary>
    [Range(1, MaxPageSize)]
    public int DefaultPageSize { get; init; }
}
