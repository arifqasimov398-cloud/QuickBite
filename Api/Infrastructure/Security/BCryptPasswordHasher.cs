namespace QuickBite.Api.Infrastructure.Security;

/// <summary>
/// BCrypt implementation of <see cref="IPasswordHasher"/> using a configurable adaptive work factor.
/// Existing valid BCrypt hashes remain verifiable regardless of future work-factor increases.
/// </summary>
public sealed class BCryptPasswordHasher(IOptions<PasswordHashingSettings> options) : IPasswordHasher
{
    private readonly int _workFactor = options.Value.WorkFactor;

    /// <summary>
    /// Generates a salted BCrypt hash after verifying the input fits within BCrypt's 72-byte UTF-8 limit.
    /// </summary>
    public string HashPassword(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            throw new ArgumentException("Password cannot be null or empty.", nameof(password));
        }

        if (ExceedsMaxByteLength(password))
        {
            throw new ArgumentException(
                $"Password must not exceed {IPasswordHasher.MaxPasswordUtf8Bytes} UTF-8 bytes.",
                nameof(password));
        }

        return BCrypt.Net.BCrypt.HashPassword(password, workFactor: _workFactor);
    }

    /// <summary>
    /// Verifies a candidate password against a stored BCrypt hash without throwing on malformed input.
    /// </summary>
    public bool VerifyPassword(string password, string passwordHash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(passwordHash))
        {
            return false;
        }

        // Reject inputs over 72 UTF-8 bytes so truncated strings can never accidentally authenticate.
        if (ExceedsMaxByteLength(password))
        {
            return false;
        }

        return BCrypt.Net.BCrypt.Verify(password, passwordHash);
    }

    /// <summary>
    /// Checks whether the UTF-8 byte count of <paramref name="password"/> exceeds BCrypt's 72-byte limit.
    /// </summary>
    public bool ExceedsMaxByteLength(string password)
    {
        return Encoding.UTF8.GetByteCount(password) > IPasswordHasher.MaxPasswordUtf8Bytes;
    }
}
