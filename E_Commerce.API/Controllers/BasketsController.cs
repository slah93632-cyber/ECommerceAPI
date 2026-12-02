using E.Commerce.Application.DTOs.Baskets;
using E.Commerce.Application.Services.Contracts;
using E_Commerce.API.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketsController(IBasketService basketService) : ApiBaseController
    {
        [HttpGet("{id}")]
        
        public async Task<ActionResult<BasketDto>> GetBasket(string id, CancellationToken ct = default)
        {
          var result = await basketService.GetBasketAsync(id, ct);
            return ToActionResult(result);
        }

        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket(BasketDto dto , CancellationToken ct )
        {
            var result = await basketService.CreateOrUpdateAsync(dto,null, ct);
            return ToActionResult(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteBasket(string id, CancellationToken ct = default)
        {
            var result = await basketService.DeleteBasketAsync(id, ct);
            return ToActionResult(result);
        }
    }
}
