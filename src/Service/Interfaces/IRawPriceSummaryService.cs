using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IRawPriceSummaryService
    {
        DateTime? GetFirstDate();

        Task<List<RawPriceSpecHourly>> RawPriceSummariesByHours(DateTime from, DateTime to);

        Task<List<RawPriceSpecDaily>> RawPriceSummariesByDays(DateTime from, DateTime to);

        Task<List<RawPriceSpecMonthly>> RawPriceSummariesByMonths(DateTime from, DateTime to);

        Task<List<RawPriceBrandHourly>> RawPriceBrandByHours(DateTime from, DateTime to);
    }
}
