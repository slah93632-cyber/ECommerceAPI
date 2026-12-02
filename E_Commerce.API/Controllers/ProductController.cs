using E.Commerce.Application.Common;
using E.Commerce.Application.DTOs.Products;
using E.Commerce.Application.Services.Contracts;
using E_Commerce.API.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductController(IProductService productService) : ApiBaseController
    {
        [HttpGet]
        [RedisCache(60)]
        public async Task<ActionResult<PaginationResult<ProductDto>>> GetAllProducts([FromQuery]ProductQuaryParams QuaryParams, CancellationToken ct = default)
        {
            var products = await productService.GetAllProductsAsync(QuaryParams, ct);
            return ToActionResult(products);
        }

        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands(CancellationToken ct = default)
        {
            var brand = await productService.GetAllBrandsAsync(ct);
            return ToActionResult(brand);
        }


        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTyeps(CancellationToken ct = default)
        {
            var type = await productService.GetAllTypesAsync(ct);
            return ToActionResult(type);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>>GetProductById( int id , CancellationToken ct = default)
        {
            var product = await productService.GetProductByIdAsync(id , ct);
            return ToActionResult(product);
        }
    }
}
