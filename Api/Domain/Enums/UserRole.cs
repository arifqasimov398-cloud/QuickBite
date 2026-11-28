namespace QuickBite.Api.Domain.Enums;

/// <summary>
/// Defines the authorization roles available within QuickBite.
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Standard customer account capable of browsing menus and placing orders.
    /// </summary>
    Customer = 1,

    /// <summary>
    /// Administrative account capable of managing menu entities, orders, and reports.
    /// </summary>
    Admin = 2
}
