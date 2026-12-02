using E.Commerce.Application.DTOs.Orders;
using E.Commerce.Application.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(IOrderService orderService) : ApiBaseController
    {
        // Post Create Order    ==> Order(BasketId , DeliveryMethodId , ShipToAddress)
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderDto orderDto, CancellationToken ct)
        {
            var email = User.FindFirstValue(ClaimTypes.Email) ?? throw new UnauthorizedAccessException(); 
            var result  = await orderService.CreateOrderAsync(orderDto, email,ct);
            return ToActionResult(result);
        }

        // Get Delivery Methods ==> List Of Delivery MethodS 
        // Get Orders Of User   ==> [Email] --> Current User For Logged In User
        // Get Order By Id Of User   ==> Id + [Email] --> Current Use For Logged In User



    }
}