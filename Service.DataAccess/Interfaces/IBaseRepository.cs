using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Service.DataAccess.Interfaces
{
    public interface IBaseRepository<T> where T : BaseModel
    {
        Task<T> GetByIdAsync(int id);
        Task<T> GetBByReferenceIdAsync(Guid referenceId);
        Task<List<T>> ListAsync();
        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
    }
}
