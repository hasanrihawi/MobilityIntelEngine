using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IBaseRepository<TEntity> Repository<TEntity>() where TEntity : BaseModel;
        int Complete();
    }
}
