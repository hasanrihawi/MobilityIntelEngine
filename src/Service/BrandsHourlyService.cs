using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace com.Service
{
    public class BrandsHourlyService : BaseService<BrandHourly>, IBrandsHourlyService
    {
        public BrandsHourlyService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public async Task<List<BrandsDailyForReturn>> GetLastBrandRatio(DateTime? dayDateTime)
        {
            if (dayDateTime == null)
                dayDateTime = DateTime.UtcNow;
            this.Log().LogInformation($"GetLastBrandRatio dayDateTime {dayDateTime}");

            var finalResults = new List<BrandsDailyForReturn>();
            var spec = new SearchCriteriaSpec<BrandHourly>();
            spec.AddInclude(x => x.Brand);
            spec.ApplyOrderBy(x => x.TimeFrame);
            var startDayDateTime = dayDateTime.Value.AddDays(-1).Date;
            this.Log().LogInformation($"GetLastBrandRatio parameter startDayDateTime {startDayDateTime}");
            spec.AddCriteria(x => x.TimeFrame >= startDayDateTime);
            var endDayDateTime = new DateTime(dayDateTime.Value.Year, dayDateTime.Value.Month, dayDateTime.Value.Day, 23, 59, 59);
            this.Log().LogInformation($"GetLastBrandRatio parameter endDayDateTime {endDayDateTime}");
            spec.AddCriteria(x => x.TimeFrame < endDayDateTime);

            var queryResult = await unitOfWork.Repository<BrandHourly>().SearchAsync(spec);
            var groupedResults =
                queryResult.Result
                    .GroupBy(c => new
                    {
                        c.Brand.ReferenceId,
                        c.Brand.Name,
                    })
                    .Select(gd => new BrandsDailyForReturn
                    {
                        BrandReferenceId = gd.Key.ReferenceId,
                        BrandName = gd.Key.Name,
                        Ratio = gd.OrderByDescending(x => x.TimeFrame).FirstOrDefault()?.Ratio ?? 200
                    });

            foreach (var res in groupedResults)
                finalResults.Add(res);
            finalResults = finalResults.OrderBy(x => x.BrandName).ToList();

            return finalResults;
        }

        public override Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            throw new NotImplementedException();
        }

        public async Task AddRang(List<BrandHourly> objs)
        {
            await unitOfWork.Repository<BrandHourly>().BulkInsert(objs);
            await unitOfWork.CompleteAsync();
        }

        public DateTime? GetLastDate()
        {
            var spec = new SearchCriteriaSpec<BrandHourly>();
            spec.ApplyOrderByDescending(c => c.TimeFrame);
            spec.ApplyPaging(0, 1);


            var result = unitOfWork.Repository<BrandHourly>().SearchAsync(spec).Result;

            if (result.Result.Any())
                return result.Result.First().TimeFrame;
            else
                return null;

        }
    }
}
