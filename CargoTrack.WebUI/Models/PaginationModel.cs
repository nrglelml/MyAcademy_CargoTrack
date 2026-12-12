using CargoTrack.DataAccess.Common;

namespace CargoTrack.WebUI.Models
{
    public class PaginationModel
    {
        public int PageNumber { get; init; }
        public int TotalPages { get; init; }
        public int TotalCount { get; init; }
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;

        public static PaginationModel From<T>(PagedResult<T> page) => new()
        {
            PageNumber = page.PageNumber,
            TotalPages = page.TotalPages,
            TotalCount = page.TotalCount
        };
    }
}