using E.Commerce.Domain.Common;
using E.Commerce.Domain.IUnitOfWork;
using E.Commerce.Domain.Repositories;
using E.Commerce.Infrastructure.Data;
using E.Commerce.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Infrastructure.UnitOfWork
{
    public class UnitOfWork(StoreDbContext context) : IUnitOfWork 
    {
        private readonly Dictionary<string, object> _repositories = [];
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var typename = typeof(TEntity).Name;
            if(_repositories.TryGetValue(typename , out object? value))           
                return (IGenericRepository <TEntity, TKey>) value;

            var repo = new GenericRepository<TEntity, TKey>(context);
            _repositories.Add(typename, repo);
            return repo;
        }


        public async Task<int> SaveChangesAsync(CancellationToken ct)        
         => await context.SaveChangesAsync(ct);
       
    }
}
