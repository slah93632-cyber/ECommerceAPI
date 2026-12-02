using E.Commerce.Domain.Entities.Baskets;
using E.Commerce.Domain.IRepositories;
using Microsoft.EntityFrameworkCore.Storage;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E.Commerce.Infrastructure.Repositories
{
    public class BasketRepository(IConnectionMultiplexer connection): IBasketRepository
    {
        private readonly StackExchange.Redis.IDatabase _database = connection.GetDatabase();
        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timeToLive = null, CancellationToken ct = default)
        {
            var value = JsonSerializer.Serialize(basket);
            var result = await _database.StringSetAsync(basket.Id,value, timeToLive ?? TimeSpan.FromDays(7));
            return result ? basket : null;
        }

        public async Task<bool> DeleteBasketAsync(string basketId, CancellationToken ct)
        {
            return await _database.KeyDeleteAsync(basketId);
        }

        public async Task<CustomerBasket?> GetBasketAsync(string basketId, CancellationToken ct)
        {      
            var valua = await _database.StringGetAsync(basketId);
            if (valua.IsNullOrEmpty) return null;
            var basket = JsonSerializer.Deserialize<CustomerBasket>(valua!);
            if (basket is null) return null;
            return  basket ;
        }
    }
}
