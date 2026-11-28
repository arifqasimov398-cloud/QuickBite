namespace QuickBite.Api.Domain.Enums;

/// <summary>
/// Represents the lifecycle state of a customer order.
/// All newly created orders start in <see cref="Pending"/>; status transitions will be implemented in Phase 08.
/// </summary>
public enum OrderStatus
{
    Pending = 1,
    Confirmed = 2,
    Preparing = 3,
    Ready = 4,
    Completed = 5,
    Cancelled = 6
}
