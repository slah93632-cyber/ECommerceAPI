using E.Commerce.Application.Services.Contracts;
using E.Commerce.Domain.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Application.Services.Classes
{
    public class CachService(ICacheRepository cacheRepository) : ICachService
    {
        public async Task<string?> GetAsynce(string key, CancellationToken ct = default)
        {
           return await cacheRepository.GetAsynce(key);
        }

        public async Task SetAsynce(string key, object value, TimeSpan? duretion = null, CancellationToken ct = default)
        {
             await cacheRepository.SetAsynce(key ,value , duretion ?? TimeSpan.FromMinutes(1));
        }
    }
}
