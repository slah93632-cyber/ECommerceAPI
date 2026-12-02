using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Application.Common
{
    public class ProductQuaryParams
    {
        public int? brandId { get; set; }
        public int? typeId { get; set; }
        public string? searchValue { get; set; }
        public ProductSortOption Sort { get; set; }

        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 5;
    }
    public enum ProductSortOption
    {
        None=0,
        NameAsc =1,
        NameDesc = 2,
        PriceAsc = 3,
        PriceDesc = 4,



    }

}
