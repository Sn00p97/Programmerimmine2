using System.Collections.Generic;

namespace KooliProjekt.Application.Infrastructure.Paging
{
    public class PagedResult<T> : PagedResultBase
    {
        public IList<T> Results { get; set; }

        public PagedResult()
        {
            Results = new List<T>();
        }

        // Tühi tulemus olukordadeks, kus päring garanteeritult midagi ei leia
        public static PagedResult<T> Empty(int pageSize)
        {
            return new PagedResult<T>
            {
                Results = new List<T>(),
                CurrentPage = 0,
                PageSize = pageSize,
                PageCount = 0,
                RowCount = 0
            };
        }
    }
}