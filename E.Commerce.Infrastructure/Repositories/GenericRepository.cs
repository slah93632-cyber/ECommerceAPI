using E.Commerce.Domain.Common;
using E.Commerce.Domain.ISpecification;
using E.Commerce.Domain.Repositories;
using E.Commerce.Infrastructure.Data;
using E.Commerce.Infrastructure.SpecificationsEvalurator;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Infrastructure.Repositories
{
    public class GenericRepository<TEntity, Tkey>(StoreDbContext context) : IGenericRepository<TEntity,Tkey> where TEntity : BaseEntity<Tkey>
    { 
        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
        => await context.Set<TEntity>().ToListAsync(ct);

        public async Task<TEntity?> GetByIdAsync(Tkey id, CancellationToken ct = default)
          => await context.Set<TEntity>().FindAsync(id,ct);
        public void Add(TEntity entity)
        => context.Set<TEntity>().Add(entity);

        public void Delete(TEntity entity)
        => context.Set<TEntity>().Remove(entity);


        public void Update(TEntity entity)
        => context.Set<TEntity>().Update(entity);

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, Tkey> specs, CancellationToken ct = default)
        {
          return await  SpecificationsEvalurator.SpecificationsEvalurator.CreateQuery(context.Set<TEntity>(),specs).ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, Tkey> specs, CancellationToken ct = default)
        {
            return await SpecificationsEvalurator.SpecificationsEvalurator.CreateQuery(context.Set<TEntity>(), specs).FirstOrDefaultAsync(ct);
        }

        public async Task<int> CountAsync(ISpecifications<TEntity, Tkey> specs, CancellationToken ct = default)
        {
            return await SpecificationsEvalurator.SpecificationsEvalurator.CreateQuery(context.Set<TEntity>(), specs).CountAsync(ct);

        }
    }
}
