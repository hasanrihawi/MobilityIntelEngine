using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IRawPriceSummaryService
    {
        Task<List<RawPriceSummary>> RawPriceSummariesByHours(DateTime from, DateTime to);
    }
}
