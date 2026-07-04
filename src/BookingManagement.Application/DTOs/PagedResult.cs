namespace BookingManagement.Application.DTOs;

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);

    public static PagedResult<T> From(IEnumerable<T> items, int page, int pageSize, int totalCount)
        => new(items.ToList(), page, pageSize, totalCount);
}
