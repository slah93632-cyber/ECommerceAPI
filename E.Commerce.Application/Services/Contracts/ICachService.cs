using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Application.Services.Contracts
{
    public interface ICachService
    {
        Task<string?> GetAsynce(string key, CancellationToken ct = default);
        Task SetAsynce(string key, object value, TimeSpan? duretion = default , CancellationToken ct = default);
    }
}
