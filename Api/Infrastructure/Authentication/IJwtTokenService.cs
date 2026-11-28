namespace QuickBite.Api.Infrastructure.Authentication;

/// <summary>
/// Represents a generated JWT access token and its UTC expiration timestamp.
/// </summary>
/// <param name="AccessToken">The compact serialized JWT bearer token.</param>
/// <param name="ExpiresAt">The UTC timestamp when the token expires.</param>
public sealed record JwtTokenResult(string AccessToken, DateTime ExpiresAt);

/// <summary>
/// Generates signed JSON Web Tokens for authenticated users.
/// </summary>
public interface IJwtTokenService
{
    /// <summary>
    /// Creates a signed JWT containing user identity, role, token identifier, and expiration claims.
    /// </summary>
    JwtTokenResult GenerateToken(User user);
}
