namespace QuickBite.Api.Application.Services;

/// <summary>
/// Centralizes ISO UTC calendar-date validation and boundary calculation so order filtering (Phase 09)
/// and sales reports (Phase 10) enforce identical date rules without duplicating logic.
/// </summary>
public static class UtcDateRangeValidator
{
    /// <summary>
    /// Validates optional <paramref name="fromDate"/> and <paramref name="toDate"/> values and computes
    /// an inclusive lower UTC timestamp (<c>00:00:00 UTC</c>) and an exclusive upper UTC timestamp
    /// (<c>ToDate + 1 day at 00:00:00 UTC</c>) evaluated strictly against <c>Order.CreatedAt</c>.
    /// Rejects inverted ranges (<c>FromDate &gt; ToDate</c>) and upper-boundary overflow (<c>9999-12-31</c>).
    /// </summary>
    public static (DateTime? FromUtcInclusive, DateTime? ToUtcExclusive) ResolveUtcDateRange(
        DateOnly? fromDate,
        DateOnly? toDate)
    {
        if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
        {
            throw new BadRequestException("FromDate cannot be later than ToDate.");
        }

        DateTime? fromUtcInclusive = fromDate.HasValue
            ? fromDate.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)
            : null;

        DateTime? toUtcExclusive = null;
        if (toDate.HasValue)
        {
            if (toDate.Value == DateOnly.MaxValue)
            {
                throw new BadRequestException("ToDate exceeds the maximum supported date boundary.");
            }

            toUtcExclusive = toDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        }

        return (fromUtcInclusive, toUtcExclusive);
    }
}
