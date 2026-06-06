using ISMTCollegePortal.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Services;

public interface IPaginationService
{
    Task<PagedResult<T>> ToPagedAsync<T>(IQueryable<T> query, int page, int pageSize, string? search = null);
}

public class PaginationService : IPaginationService
{
    public async Task<PagedResult<T>> ToPagedAsync<T>(IQueryable<T> query, int page, int pageSize, string? search = null)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 5, 100);

        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagedResult<T>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            SearchTerm = search
        };
    }
}
