using System.ComponentModel.DataAnnotations;

namespace MiniBank.Auth.Api.Configuration;

/// <summary>
/// Settings for the JWTs Auth issues, bound from the "Jwt" config section.
/// Non-secret values only: the signing key lives in User Secrets (Secrets Manager on AWS).
/// The signing algorithm (RS256) is deliberately NOT here: it is a security rule,
/// fixed in code, so nobody can downgrade it through config.
/// </summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    /// <summary>
    /// Written into every token as the <c>iss</c> claim: "who issued this token".
    /// Accounts only accepts tokens whose issuer matches this value exactly.
    /// </summary>
    [Required]
    public string Issuer { get; init; } = string.Empty;

    /// <summary>
    /// Written into every token as the <c>aud</c> claim: "which service this token is for".
    /// Accounts rejects tokens issued for any other audience, so a token meant for
    /// one service can't be replayed against another.
    /// </summary>
    [Required]
    public string Audience { get; init; } = string.Empty;

    /// <summary>
    /// How long an access token (the JWT) is valid; becomes the <c>exp</c> claim.
    /// A JWT can't be revoked, so this is the window a stolen token stays usable: keep it short.
    /// </summary>
    [Range(1, 60)]
    public int AccessTokenLifetimeMinutes { get; init; }

    /// <summary>
    /// How long a refresh token is valid, i.e. how long until the user must log in again.
    /// Stored server-side, so unlike the JWT it can be revoked.
    /// </summary>
    [Range(1, 30)]
    public int RefreshTokenLifetimeDays { get; init; }
}
