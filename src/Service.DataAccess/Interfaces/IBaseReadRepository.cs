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

        Task<List<LinkStatistics>> GetReportedLinksStatistics(DateTime from, DateTime to, int skip, int take, Guid? specificationReferenceId = null, LinkActivityStatusEnum? status = null, Guid? linkReferenceId = null, string createdBy = null, string providerName = null, string productName = null, string brandName = null, string categoryName = null, string sortBy = null, string sortDirection = null);

        Task<int> GetReportedLinksStatisticsCount(DateTime from, DateTime to, Guid? specificationReferenceId = null, LinkActivityStatusEnum? status = null, Guid? linkReferenceId = null, string createdBy = null, string providerName = null, string productName = null, string brandName = null, string categoryName = null);

        Task<List<Link>> BookLinks(int nextInterval, int count, int excludedProviderId = -1);

        Task<int> FailedLinksCount(int duration);

        Task<int> FailedLinksDeactivate(int duration);

        Task<List<LinksStatus>> GetLinksStatus(string criteria);
    }
}
