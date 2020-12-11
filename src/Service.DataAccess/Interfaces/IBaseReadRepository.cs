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
        Task<List<RawPriceSpecHourly>> RawPriceSummaryByHour(DateTime from, DateTime to);

        Task<List<RawPriceSpecDaily>> RawPriceSummaryByDay(DateTime from, DateTime to);

        Task<List<RawPriceSpecMonthly>> RawPriceSummaryByMonthly(DateTime from, DateTime to);

        Task<List<RawPriceBrandHourly>> RawPriceBrandByMonthly(DateTime from, DateTime to);

        Task<List<LinkStatistics>> GetReportedLinksStatistics(DateTime from, DateTime to, int skip, int take, Guid? specificationReferenceId = null, LinkActivityStatus? status = null);
        Task<List<Link>> BookLinks(int nextInterval, int count, int excludedProviderId = -1);

        Task<int> GetReportedLinksStatisticsCount(DateTime from, DateTime to, Guid? specificationReferenceId = null, LinkActivityStatus? status = null);

    }
}
