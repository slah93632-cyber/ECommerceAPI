using E.Commerce.Application.Common;
using E.Commerce.Application.DTOs.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Application.Services.Contracts
{
    public interface IBasketService
    {
        Task<Result<BasketDto>>GetBasketAsync(string basketId,CancellationToken ct);

        Task<Result<BasketDto>> CreateOrUpdateAsync(BasketDto dto , TimeSpan? timeToLive = default , CancellationToken ct = default);

        Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct);

    }
}
