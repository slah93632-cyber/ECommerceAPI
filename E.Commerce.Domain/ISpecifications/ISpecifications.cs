using E.Commerce.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Domain.ISpecification
{
    public interface ISpecifications<TEntity , TKey> where TEntity : BaseEntity<TKey> 
    {
        ICollection<Expression<Func<TEntity,object>>> IncludeExpression { get; } 
        Expression<Func<TEntity, bool>> Criteria { get; }
        Expression<Func<TEntity, object>>? orderBy { get; }
        Expression<Func<TEntity, object>>? orderByDescending { get; }
        
        int Take { get; }
        int Skip { get; }
        bool IPaginated { get; }




    }
}
