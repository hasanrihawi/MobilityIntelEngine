using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Interfaces
{
    public interface IBaseRepository<T> where T : BaseModel
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        T GetById(int id);

        T GetByReferenceId(Guid referenceId);
    }
}
