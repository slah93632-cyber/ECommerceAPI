using AutoMapper;
using E.Commerce.Application.BaseSpecifications;
using E.Commerce.Application.Common;
using E.Commerce.Application.DTOs.Products;
using E.Commerce.Application.Services.Contracts;
using E.Commerce.Domain.Entities.Products;
using E.Commerce.Domain.IUnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Application.Services.Classes
{
    public class ProductService(IUnitOfWork unitOfWork , IMapper mapper) : IProductService
    {
        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(ct);
            var brandDtos = mapper.Map<IReadOnlyList<BrandDto>>(brands);
            return Result <IReadOnlyList<BrandDto>>.Ok(brandDtos);
        }

        public async Task<Result<PaginationResult<ProductDto>>> GetAllProductsAsync(ProductQuaryParams QuaryParams, CancellationToken ct = default)
        {
            var specs = new ProductWithBrandAndType(QuaryParams);

            var products = await unitOfWork.GetRepository<Product, int>().GetAllAsync(specs,ct);
            var productDtos = mapper.Map<IReadOnlyList<ProductDto>>(products);
            var countSpecs = new ProductsCountSpicfications(QuaryParams);
            var count = await unitOfWork.GetRepository<Product, int>().CountAsync(countSpecs, ct);
            var value = new PaginationResult<ProductDto>(QuaryParams.PageIndex, QuaryParams.PageSize,count, productDtos);
            return Result<PaginationResult<ProductDto>>.Ok(value);
        }

        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var types = await unitOfWork.GetRepository<ProductType, int>().GetAllAsync(ct);
            var typeDtos = mapper.Map<IReadOnlyList<TypeDto>>(types);
            return Result<IReadOnlyList<TypeDto>>.Ok(typeDtos);
        }

        public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
        {
            var specs = new ProductWithBrandAndType(id);

            var product = await unitOfWork.GetRepository<Product, int>().GetByIdAsync(specs,ct);
            if(product is null)
            {
                return Result<ProductDto>.Fail(Error.NotFound("Product.NotFound", $"Product With id {id} Is Not Found !"));
            }
            var productDto = mapper.Map<ProductDto>(product);
            return Result<ProductDto>.Ok(productDto);
        }
    }
}
