using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Service.DataAccess.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IBaseRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity;
        IBaseReadRepository  ReadRepository();
        ISqlCommandRepository SqlCommandRepository();
        Task<int> CompleteAsync();
    }
}
