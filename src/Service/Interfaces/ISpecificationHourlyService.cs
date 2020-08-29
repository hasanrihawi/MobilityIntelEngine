using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface ISpecificationHourlyService : IBaseService
    {
        Task AddRang(List<SpecificationHourly> objs);
        DateTime? GetLastDate();
    }
}
