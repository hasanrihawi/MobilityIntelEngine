using com.API.Models;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Service.DataAccess.Interfaces
{
    public interface IBaseRepository<T> where T : BaseEntity
    {
        Task<T> GetByIdAsync(long id, bool eager = true);
        Task<T> SingleOrDefaultAsync(Expression<Func<T, bool>> predicate, bool eager = true);
        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool eager = true);
        Task<T> GetByReferenceIdAsync(Guid referenceId, bool eager = true);
        Task<SearchResult<T>> SearchAsync(ISpecification<T> specification = null);
        Task<int> CountAsync(ISpecification<T> specification = null);
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<T> PatchAsync(T entity, params Expression<Func<T, object>>[] updatedProperties);
        Task DeleteAsync(T entity);
        Task MarkAsDeletedAsync(Guid referenceId);
        Task DeleteByReferenceIdAsync(Guid referenceId);

        Task BulkInsert(List<T> entities);
    }
}
