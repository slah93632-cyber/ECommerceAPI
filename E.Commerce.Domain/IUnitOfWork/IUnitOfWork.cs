using E.Commerce.Domain.Common;
using E.Commerce.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Domain.IUnitOfWork
{
    public interface IUnitOfWork
    {
        IGenericRepository<TEntity,TKey> GetRepository<TEntity, TKey>()where TEntity : BaseEntity<TKey>;
        Task<int> SaveChangesAsync(CancellationToken ct);
    }
}
