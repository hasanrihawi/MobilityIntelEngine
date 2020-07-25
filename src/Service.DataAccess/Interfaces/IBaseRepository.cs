using com.API.Models.SearchModel;
using Service.DataAccess.Model;
using System;
using System.Threading.Tasks;

namespace Service.DataAccess.Interfaces
{
    public interface IBaseRepository<T> where T : BaseModel
    {
        Task<T> GetByIdAsync(int id);
        Task<T> GetByReferenceIdAsync(Guid referenceId);
        Task<SearchResult<T>> SearchAsync(ISpecification<T> specification = null);
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task DeleteByReferenceIdAsync(Guid referenceId);
    }
}
