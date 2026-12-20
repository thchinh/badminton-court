using Microsoft.EntityFrameworkCore;

namespace BadmintonCourt.Contracts.Dtos;
public class PagedResponse<T>(IEnumerable<T> items, int count, int pageNumber, int pageSize)
{
    public IEnumerable<T> Items { get; set; } = items;
    public int PageNumber { get; set; } = pageNumber;
    public int PageSize { get; set; } = pageSize;
    public int TotalRecords { get; set; } = count;
    public int TotalPages => (int)Math.Ceiling((double)TotalRecords / PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;

    public static async Task<PagedResponse<T>> CreateAsync(
        IQueryable<T> source,
        int? pageNumber,
        int? pageSize,
        CancellationToken cancellationToken = default)
    {
        // Guard against invalid page numbers/sizes
        var normalizePageNumber = (pageNumber == null || pageNumber < 1) ? 1 : pageNumber.Value;
        var normalizePageSize = (pageSize == null || pageNumber < 1) ? 20 : (pageSize > 50 ? 50 : pageSize.Value);

        var count = await source.CountAsync(cancellationToken);
        var items = await source
            .Skip((normalizePageNumber - 1) * normalizePageSize)
            .Take(normalizePageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<T>(items, count, normalizePageNumber, normalizePageSize);
    }
}