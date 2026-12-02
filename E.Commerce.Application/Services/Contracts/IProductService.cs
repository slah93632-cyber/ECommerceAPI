using E.Commerce.Application.Common;
using E.Commerce.Application.DTOs.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Application.Services.Contracts
{
    public interface IProductService
    {
        Task<Result<PaginationResult<ProductDto>>> GetAllProductsAsync(ProductQuaryParams QuaryParams, CancellationToken ct = default);     
        Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default);      
        Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default);
        Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default);
    }
}
