using com.API.Models;
using Microsoft.EntityFrameworkCore;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Properties;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service.DataAccess.Repository
{
    public class ReadRepository : IBaseReadRepository
    {
        protected readonly DbContext _context;

        public ReadRepository(DbContext context)
        {
            _context = context;
        }

        public async Task<List<RawPriceSpecHourly>> RawPriceSummaryByHour(DateTime from, DateTime to)
        {
            return await _context.Set<RawPriceSpecHourly>().FromSqlRaw(Resources.RawPriceSummaryHourly, from, to).ToListAsync();
        }

        public async Task<List<RawPriceSpecDaily>> RawPriceSummaryByDay(DateTime from, DateTime to)
        {
            return await _context.Set<RawPriceSpecDaily>().FromSqlRaw(Resources.RawPriceSummaryDaily, from, to).ToListAsync();
        }

        public async Task<List<RawPriceSpecMonthly>> RawPriceSummaryByMonthly(DateTime from, DateTime to)
        {
            return await _context.Set<RawPriceSpecMonthly>().FromSqlRaw(Resources.RawPriceSummaryMontly, from, to).ToListAsync();
        }

        public async Task<List<RawPriceBrandHourly>> RawPriceBrandByMonthly(DateTime from, DateTime to)
        {
            return await _context.Set<RawPriceBrandHourly>().FromSqlRaw(Resources.RawPriceSummaryBrandHourly, from, to).ToListAsync();
        }

        public async Task<List<LinkStatistics>> GetReportedLinksStatistics(DateTime from, DateTime to, int skip, int take, Guid? specificationReferenceId = null, LinkActivityStatusEnum? status = null, Guid? linkReferenceId = null, string createdBy = null, string providerName = null, string productName = null, string brandName = null, string categoryName = null, string sortBy = null, string sortDirection = null)
        {
            return await _context.Set<LinkStatistics>().FromSqlRaw(Resources.ReportedLinksStatistics, from, to, specificationReferenceId, status, linkReferenceId, createdBy, providerName, productName, brandName, categoryName, sortBy, sortDirection, skip, take).ToListAsync();
        }

        public async Task<int> GetReportedLinksStatisticsCount(DateTime from, DateTime to, Guid? specificationReferenceId = null, LinkActivityStatusEnum? status = null, Guid? linkReferenceId = null, string createdBy = null, string providerName = null, string productName = null, string brandName = null, string categoryName = null)
        {
            var res = await _context.Set<CountResult>().FromSqlRaw(Resources.ReportedLinksStatisticsCount, from, to, specificationReferenceId, status, linkReferenceId, createdBy, providerName, productName, brandName, categoryName).ToListAsync();
            return res[0].Count;
        }

        public async Task<List<Link>> BookLinks(int nextInterval, int count, int[] excludedProviderId)
        {
            var ids = string.Join(",", excludedProviderId);
            var sql = string.Format(Resources.BookLinks, nextInterval, count, ids);
            return await _context.Set<Link>().FromSqlRaw(sql).ToListAsync();
        }

        public async Task<int> FailedLinksCount(int duration)
        {
            var res = await _context.Set<CountResult>().FromSqlRaw(Resources.FailedLinksCount, duration).ToListAsync();
            return res[0].Count;
        }

        public async Task<int> FailedLinksDeactivate(int duration)
        {
            var res = await _context.Database.ExecuteSqlRawAsync(Resources.FailedLinksDeactivate, duration);
            return res;
        }

        public async Task<List<LinksStatus>> GetLinksStatus(string criteria)
        {
            var sql = string.Format(Resources.LinksStatus, criteria);
            return await _context.Set<LinksStatus>().FromSqlRaw(sql).ToListAsync();
        }
    }
}
