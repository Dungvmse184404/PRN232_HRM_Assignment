namespace HRM.Assignment.BuildingBlocks.Contracts.Common;

/// <summary>
/// A single page of a larger result set, plus the paging metadata a
/// client needs to request the next page.
/// </summary>
public sealed class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPrevious => PageNumber > 1;
    public bool HasNext => PageNumber < TotalPages;

    public static PagedResult<T> Create(IReadOnlyList<T> items, int pageNumber, int pageSize, int totalCount)
        => new() { Items = items, PageNumber = pageNumber, PageSize = pageSize, TotalCount = totalCount };
}
