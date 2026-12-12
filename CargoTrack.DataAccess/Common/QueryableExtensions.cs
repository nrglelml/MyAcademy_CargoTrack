using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Common
{
    public static class QueryableExtensions
    {
        public const int DefaultPageSize = 10;
        public const int MaxPageSize = 100;

        //Önce toplam kaydı sayar, sonra yalnızca istenen sayfayı veritabanından çeker
        public static async Task<PagedResult<T>> ToPagedResultAsync<T>(this IQueryable<T> query, int pageNumber, int pageSize)
        {
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize <= 0 ? DefaultPageSize : pageSize, 1, MaxPageSize);

            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<T>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}
