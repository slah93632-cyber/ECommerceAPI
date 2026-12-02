using E.Commerce.Application.Common;
using E.Commerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Application.BaseSpecifications
{
    public class ProductsCountSpicfications : BaseSpecifications<Product,int>
    {
        public ProductsCountSpicfications(ProductQuaryParams QuaryParams) :
            base
            (
                P =>
                (!QuaryParams.brandId.HasValue || P.BrandId == QuaryParams.brandId)
                &&
                (!QuaryParams.typeId.HasValue || P.TypeId == QuaryParams.typeId)
                &&
                (string.IsNullOrWhiteSpace(QuaryParams.searchValue) || P.Name.ToLower().Contains(QuaryParams.searchValue.ToLower()))
            )
        {

        }
    }
}
