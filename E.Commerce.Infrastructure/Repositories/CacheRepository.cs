using E.Commerce.Domain.IRepositories;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E.Commerce.Infrastructure.Repositories
{
    internal class CacheRepository(IConnectionMultiplexer connection) : ICacheRepository
    {
        private readonly IDatabase _database = connection.GetDatabase();
        public async Task<string?> GetAsynce(string key, CancellationToken ct = default)
        {
            var value = await _database.StringGetAsync(key);
            if (value.IsNullOrEmpty) return null;
            return value;
        }

        public async Task SetAsynce(string key, object value, TimeSpan? duretion = null)
        {
            var RedisValue = JsonSerializer.Serialize(value);
            var result = await _database.StringSetAsync(key, RedisValue, duretion ?? TimeSpan.FromMinutes(1));
        }
    }
}
