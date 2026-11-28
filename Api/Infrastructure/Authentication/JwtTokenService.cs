namespace QuickBite.Api.Infrastructure.Authentication;

/// <summary>
/// Issues HMAC-SHA256 signed JWT tokens configured through <see cref="JwtSettings"/>.
/// </summary>
public sealed class JwtTokenService(IOptions<JwtSettings> jwtOptions) : IJwtTokenService
{
    private readonly JwtSettings _settings = jwtOptions.Value;

    /// <summary>
    /// Generates a signed JWT access token embedding user ID, email, role, unique token ID, and UTC expiration.
    /// </summary>
    public JwtTokenResult GenerateToken(User user)
    {
        ArgumentNullException.ThrowIfNull(user);

        DateTime utcNow = DateTime.UtcNow;
        DateTime expiresAt = utcNow.AddMinutes(_settings.ExpirationMinutes);

        // Include a unique jti claim per issued token to support audit logging and future revocation strategies.
        Claim[] claims =
        [
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(
                JwtRegisteredClaimNames.Iat,
                EpochTime.GetIntDate(utcNow).ToString(),
                ClaimValueTypes.Integer64)
        ];

        SymmetricSecurityKey signingKey = new(Encoding.UTF8.GetBytes(_settings.SecretKey));
        SigningCredentials signingCredentials = new(signingKey, SecurityAlgorithms.HmacSha256);

        JwtSecurityToken token = new(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: utcNow,
            expires: expiresAt,
            signingCredentials: signingCredentials);

        string accessToken = new JwtSecurityTokenHandler().WriteToken(token);
        return new JwtTokenResult(accessToken, expiresAt);
    }
}
