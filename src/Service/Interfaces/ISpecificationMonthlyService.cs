using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface ISpecificationMonthlyService : IBaseService
    {
        Task AddRang(List<SpecificationMonthly> objs);
        DateTime? GetLastDate();
    }
}
