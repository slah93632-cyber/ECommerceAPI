using AutoMapper;
using E.Commerce.Application.Common;
using E.Commerce.Application.DTOs.Baskets;
using E.Commerce.Application.Services.Contracts;
using E.Commerce.Domain.Entities.Baskets;
using E.Commerce.Domain.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Application.Services.Classes
{
    public class BasketService(IBasketRepository basketRepository , IMapper mapper) : IBasketService
    {
        public async Task<Result<BasketDto>> CreateOrUpdateAsync(BasketDto dto, TimeSpan? timeToLive = null, CancellationToken ct = default)
        {
            var basket = mapper.Map<CustomerBasket>(dto);
            var result = await basketRepository.CreateOrUpdateBasketAsync(basket, timeToLive, ct);
            if (result is null)
            {
                return Result<BasketDto>.Fail(Error.Failure("Basket.CreateOrUpdate.Failure", "Fail Create Or Update the basket"));
            }
            return Result<BasketDto>.Ok(dto);
        }

        public async Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct)
        {
            var basket = await basketRepository.GetBasketAsync(basketId, ct);
            if (basket is null)
                return Result<bool>.Fail(Error.NotFound("basket.NotFound", $"Basket with id {basketId}is not Found"));

            var result = await basketRepository.DeleteBasketAsync(basketId, ct);
            return result ?
                Result<bool>.Ok(result)
                :
                Result<bool>.Fail(Error.Failure("Basket.Delete.Failure",$"Can Not Delete This Baket wiht Id {basketId}"));
        }

        public async Task<Result<BasketDto>> GetBasketAsync(string basketId, CancellationToken ct)
        {
            var basket = await basketRepository.GetBasketAsync(basketId, ct);
            if (basket is null)
                return Result<BasketDto>.Fail(Error.NotFound("basket.NotFound", $"Basket with id {basketId}is not Found"));
            var dto =  mapper.Map<BasketDto>(basket);
            return Result<BasketDto>.Ok(dto);
        }
    }
}
