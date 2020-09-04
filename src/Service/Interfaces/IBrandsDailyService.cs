
using com.API.Models;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IBrandsDailyService : IBaseService
    {
        public Task<List<BrandsDailyForReturn>> GetByIds(DateTime dayDateTime);

        Task AddRang(List<BrandDaily> objs);
        DateTime? GetLastDate();
    }
}
