using com.API.Models;
using Microsoft.EntityFrameworkCore;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.DataAccess.Specifications
{
    public class SpecificationEvaluator<TEntity>
        where TEntity : BaseEntity
    {
        public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> inputQuery, ISpecification<TEntity> specification)
        {
            var query = inputQuery;

            if (specification == null)
                return query;

            // modify the IQueryable using the specification's criteria expression
            if (specification.Criteria != null)
            {
                query = query.Where(specification.Criteria);
            }

            // Includes all expression-based includes
            query = specification.Includes.Aggregate(query,
                                    (current, include) => current.Include(include));

            // Include any string-based include statements
            query = specification.IncludeStrings.Aggregate(query,
                                    (current, include) => current.Include(include));

            // Apply ordering if expressions are set
            if (specification.OrderBy != null)
            {
                query = query.OrderBy(specification.OrderBy);
            }
            else if (specification.OrderByDescending != null)
            {
                query = query.OrderByDescending(specification.OrderByDescending);
            }

            if (specification.GroupBy != null)
            {
                query = query.GroupBy(specification.GroupBy).SelectMany(x => x);
            }

            // Apply paging if enabled
            if (specification.IsPagingEnabled)
            {
                query = query.Skip(specification.Skip)
                             .Take(specification.Take);
            }
            return query;
        }

        public static async Task<SearchResult<TEntity>> GetSearch(IQueryable<TEntity> inputQuery, ISpecification<TEntity> specification)
        {
            SearchResult<TEntity> result = new SearchResult<TEntity>();
            Task<int> resultTotalCount;
            if (specification != null && specification.Criteria != null)
                resultTotalCount = inputQuery.CountAsync(specification.Criteria);
            else
                resultTotalCount = inputQuery.CountAsync();

            result.TotalCount = await resultTotalCount;

            var query = GetQuery(inputQuery, specification);

            var resultList = await query.ToListAsync();

            result.Result = resultList;
            return result;
        }

        public static async Task<int> Count(IQueryable<TEntity> inputQuery, ISpecification<TEntity> specification)
        {
            Task<int> resultTotalCount;
            if (specification != null && specification.Criteria != null)
                resultTotalCount = inputQuery.CountAsync(specification.Criteria);
            else
                resultTotalCount = inputQuery.CountAsync();

            return await resultTotalCount;
        }
    }
}
