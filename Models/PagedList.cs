using Microsoft.EntityFrameworkCore;

namespace HeThongVanBangSo.Models;

public interface IPagedList
{
    int Page { get; }
    int PageCount { get; }
    int Total { get; }
}

public sealed class PagedList<T> : List<T>, IPagedList
{
    private const int PageSize = 30;
    public int Page { get; private init; }
    public int PageCount { get; private init; }
    public int Total { get; private init; }

    public static async Task<PagedList<T>> LoadAsync(IOrderedQueryable<T> query, int page)
    {
        var count = await query.CountAsync();
        var pages = Math.Max(1, (count + PageSize - 1) / PageSize);
        page = Math.Clamp(page, 1, pages);
        var result = new PagedList<T> { Page = page, PageCount = pages, Total = count };
        result.AddRange(await query.Skip((page - 1) * PageSize).Take(PageSize).ToListAsync());
        return result;
    }
}
