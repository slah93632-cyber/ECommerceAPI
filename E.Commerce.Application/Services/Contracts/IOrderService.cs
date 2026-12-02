using E.Commerce.Application.Common;
using E.Commerce.Application.DTOs.Orders;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Application.Services.Contracts
{
    public interface IOrderService
    {
        // Create Order  : Order(BasketId , DeliveryMethodId , ShipToAddress) --> order
       Task<Result<OrderToReturnDto>> CreateOrderAsync(OrderDto dto ,string email , CancellationToken ct);
       
        //Get All Product For Specifice User
        Task<Result<IReadOnlyList<OrderToReturnDto>>>GetOrderForSpecificeUserAsync(string email , CancellationToken ct = default );
        Task<Result<OrderToReturnDto>> GetOrderByIdForSpecificeUserAsync(string orderId,string email, CancellationToken ct = default);


    }
}
