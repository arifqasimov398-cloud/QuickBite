namespace QuickBite.Api.Infrastructure.Security;

/// <summary>
/// Abstraction for secure password hashing and constant-time verification.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>
    /// Maximum password length supported by BCrypt in UTF-8 bytes.
    /// Inputs longer than 72 UTF-8 bytes are silently truncated by BCrypt and must therefore be rejected upfront.
    /// </summary>
    const int MaxPasswordUtf8Bytes = 72;

    /// <summary>
    /// Hashes a plain-text password using a salted adaptive hash algorithm.
    /// </summary>
    string HashPassword(string password);

    /// <summary>
    /// Verifies a plain-text password candidate against a stored hash.
    /// </summary>
    bool VerifyPassword(string password, string passwordHash);

    /// <summary>
    /// Returns <c>true</c> if the password exceeds the maximum supported UTF-8 byte length.
    /// </summary>
    bool ExceedsMaxByteLength(string password);
}
