
using com.API.Models;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IEditionMonthlyService : IBaseService
    {
        Task AddRang(List<EditionMonthly> objs);

        DateTime? GetLastDate();

    }
}
