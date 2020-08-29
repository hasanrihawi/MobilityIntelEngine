using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface ISpecificationDailyService : IBaseService
    {
        Task AddRang(List<SpecificationDaily> objs);
        DateTime? GetLastDate();
    }
}
