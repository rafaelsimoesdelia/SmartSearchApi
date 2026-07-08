using System;
using System.Collections.Generic;
using System.Text;

namespace vivestone.bff.Core.Dtos.Responses
{
    public class PagedResult<T>
    {

        public int Page { get; set; }
        public int PageSize { get; set; }
        public int Total { get; set; }
        public int TotalPages { get; set; }
        public IEnumerable<T> Data { get; set; } = [];
    }
}
