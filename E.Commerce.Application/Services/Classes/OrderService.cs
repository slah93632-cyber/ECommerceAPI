using AutoMapper;
using E.Commerce.Application.Common;
using E.Commerce.Application.DTOs.Orders;
using E.Commerce.Application.Services.Contracts;
using E.Commerce.Domain.Entities.Orders;
using E.Commerce.Domain.Entities.Products;
using E.Commerce.Domain.IRepositories;
using E.Commerce.Domain.IUnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Application.Services.Classes
{
    public class OrderService(
        IMapper mapper ,
        IUnitOfWork unitOfWork,
        IBasketRepository repository
        ) : IOrderService
    {
        public async Task<Result<OrderToReturnDto>> CreateOrderAsync(OrderDto dto, string email, CancellationToken ct)
        {
            // Create Order

            //Address
            var orderAddress = mapper.Map<OrderAddress>(dto.ShipToAddress);

            //OrderItems
            //Get Basket By Id
            var basket = await repository.GetBasketAsync(dto.BasketId,ct);
            if (basket is null)
                return Result<OrderToReturnDto>.Fail(Error.NotFound("Basket.NotFound", $"Basket with id{dto.BasketId} is not found"));

            if (basket.Items.Count == 0)
                return Result<OrderToReturnDto>.Fail(Error.NotFound("Basket is Empty", $"can not create order with basket id{basket.Id}"));

            var orderItems = new List<OrderItem>();

            //convert BasketItem to OrderItems
            foreach (var item in basket.Items)
            {
                var product = await unitOfWork.GetRepository<Product, int>().GetByIdAsync(item.id,ct);
                 if(product is null)
                    return Result<OrderToReturnDto>.Fail(Error.NotFound("Product.NotFound", $"Product with id{item.id} is not found"));
                
                 var productItems = new ProductItemOrdered(product.Id,product.Name,product.PictureUrl);
                  if(product.Price != item.Price) item.Price = item.Price;

                var orderItem = new OrderItem(productItems, item.Price, item.Quantity);
                orderItems.Add(orderItem);
            }

            //Delivery Method
            var deliveryMethod = await unitOfWork.GetRepository<DeliveryMethod,int>().GetByIdAsync(dto.DeliveryMethodId, ct);
            if (deliveryMethod is null)
                return Result<OrderToReturnDto>.Fail(Error.NotFound("deliveryMethod.NotFound", $"deliveryMethod with id{dto.DeliveryMethodId} is not found"));


            //SubTotal
            var SubTotal = orderItems.Sum(OI => OI.Price *  OI.Quantity);


            var order = new Order(email, orderAddress,orderItems, deliveryMethod, SubTotal);

            unitOfWork.GetRepository<Order,Guid>().Add(order);
            var count = await unitOfWork.SaveChangesAsync(ct);
            if (count <= 0)
                return Result<OrderToReturnDto>.Fail(Error.Failure("create.order.failure", "can not create this order"));

            await repository.DeleteBasketAsync(dto.BasketId , ct);

           var orderReturn = mapper.Map<OrderToReturnDto>(order);
            return Result<OrderToReturnDto>.Ok(orderReturn);


        }

        public Task<Result<OrderToReturnDto>> GetOrderByIdForSpecificeUserAsync(string orderId, string email, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Result<IReadOnlyList<OrderToReturnDto>>> GetOrderForSpecificeUserAsync(string email, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
