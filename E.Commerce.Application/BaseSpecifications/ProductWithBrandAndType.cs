using E.Commerce.Application.Common;
using E.Commerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Application.BaseSpecifications
{
    public class ProductWithBrandAndType : BaseSpecifications<Product , int>
    {
        public ProductWithBrandAndType(ProductQuaryParams QuaryParams) : 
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
            AddInclude(P => P.Brand);
            AddInclude(P => P.Type);


            switch (QuaryParams.Sort)
            {                              
                case ProductSortOption.NameAsc:
                    AddOrderBy(P => P.Name);
                    break;
                case ProductSortOption.NameDesc:
                    AddOrderByDescending(P => P.Name);
                    break;
                case ProductSortOption.PriceAsc:
                    AddOrderBy(P => P.Price);

                    break;
                case ProductSortOption.PriceDesc:
                    AddOrderByDescending(P => P.Price);
                    break;
                default:
                    AddOrderBy(P => P.Id);
                    break;
            }

            ApplayPaginatain(QuaryParams.PageIndex,QuaryParams.PageSize);
        }

        public ProductWithBrandAndType(int id) : base(P => P.Id == id)
        {
            AddInclude(P => P.Brand);
            AddInclude(P => P.Type);
        }
    }
}
