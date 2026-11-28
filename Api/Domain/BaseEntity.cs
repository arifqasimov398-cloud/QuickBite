namespace QuickBite.Api.Domain;

/// <summary>
/// Base class for all persistent domain entities in QuickBite.
/// Provides a globally unique identifier and UTC audit timestamps managed automatically by <see cref="AppDbContext"/>.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Gets or sets the unique identifier for the entity.
    /// Uses Version 7 UUIDs to preserve chronological ordering and minimize SQL Server clustered index fragmentation.
    /// </summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>
    /// Gets or sets the UTC timestamp indicating when the entity was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the UTC timestamp indicating when the entity was last updated, if ever.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}
