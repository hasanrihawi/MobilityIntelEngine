
using com.API.Models;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IBrandsHourlyService : IBaseService
    {
        public Task<List<BrandsDailyForReturn>> GetLastBrandRatio(DateTime? dayDateTime);

        Task AddRang(List<BrandHourly> objs);
        DateTime? GetLastDate();
    }
}
