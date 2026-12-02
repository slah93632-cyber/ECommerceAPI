using E.Commerce.Application.BaseSpecifications;
using E.Commerce.Domain.Common;
using E.Commerce.Domain.ISpecification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Infrastructure.SpecificationsEvalurator
{
    public static class SpecificationsEvalurator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> InputQuary ,ISpecifications<TEntity, TKey> specs) where TEntity : BaseEntity<TKey>
        {
            var quary = InputQuary;
            if (specs.Criteria is not null)
            {
                quary = quary.Where(specs.Criteria);
            }

            if(specs.IncludeExpression.Any())
            {
               quary = specs.IncludeExpression.Aggregate(quary, (currentQuary, includeExpression) => currentQuary.Include(includeExpression));
            }

            if (specs.orderBy is not null)
            {
                quary = quary.OrderBy(specs.orderBy);
            }
            else if(specs.orderByDescending is not null)
            {
                quary = quary.OrderByDescending(specs.orderByDescending);
            }

            if (specs.IPaginated)
            {
                quary = quary.Skip(specs.Skip).Take(specs.Take);
            }

            return quary;
        }
            
    }        
}
