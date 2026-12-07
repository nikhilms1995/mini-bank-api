using System.ComponentModel.DataAnnotations;

namespace MiniBank.Accounts.Api.Configuration;

/// <summary>
/// What Accounts expects in the JWTs it receives, bound from the "Jwt" config section.
/// Accounts only validates tokens, never issues them, so there are no lifetimes here.
/// Deliberately its own class, not shared with Auth: services are coupled by the
/// token contract (matching config values), not by a project reference.
/// </summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    /// <summary>
    /// Must equal Auth's <c>Jwt:Issuer</c>. Tokens whose <c>iss</c> claim differs are rejected.
    /// </summary>
    [Required]
    public string Issuer { get; init; } = string.Empty;

    /// <summary>
    /// This service's own name. Must equal Auth's <c>Jwt:Audience</c>. Tokens whose
    /// <c>aud</c> claim differs were issued for another service and are rejected.
    /// </summary>
    [Required]
    public string Audience { get; init; } = string.Empty;
}
