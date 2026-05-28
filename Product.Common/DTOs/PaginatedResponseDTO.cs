using System.Collections.Generic;

namespace Product.Common.DTOs
{
    /// <summary>
    /// Generic paginated response
    /// </summary>
    public class PaginatedResponseDTO<T>
    {
        public int TotalRecords { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public List<T> Data { get; set; }
    }
}