using com.API.Models;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Service.DataAccess.Interfaces
{
    public interface IBaseReadRepository
    {
        Task<List<RawPriceSummary>> RawPriceSummary(DateTime from, DateTime to);
    }
}
