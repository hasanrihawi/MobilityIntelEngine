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

namespace com.Service
{
    public class BrandsDailyService : BaseService<BrandDaily>, IBrandsDailyService
    {
        public BrandsDailyService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {
            
        }

        public async Task<List<BrandsDailyForReturn>> GetByIds(DateTime dayDateTime)
        {
            var finalResults = new List<BrandsDailyForReturn>();
            var spec = new SearchCriteriaSpec<BrandDaily>();
            spec.AddInclude(x => x.Brand);
            spec.ApplyOrderBy(x => x.TimeFrame);
            spec.AddCriteria(x => x.TimeFrame >= new DateTime(dayDateTime.Year, dayDateTime.Month, dayDateTime.Day));
            var nextdayDateTime = dayDateTime.AddDays(1);
            spec.AddCriteria(x => x.TimeFrame < new DateTime(nextdayDateTime.Year, nextdayDateTime.Month, nextdayDateTime.Day));

            var queryResult = await unitOfWork.Repository<BrandDaily>().SearchAsync(spec);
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
                        BrandName= gd.Key.Name,
                        //TimeFrame = gd.FirstOrDefault().TimeFrame,
                        Ratio = gd.Average(c => c.Ratio),
                    });

            foreach (var res in groupedResults)
                finalResults.Add(res);

            return finalResults;
        }

        public override Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            throw new NotImplementedException();
        }

        public async Task AddRang(List<BrandDaily> objs)
        {
            await unitOfWork.Repository<BrandDaily>().BulkInsert(objs);
            await unitOfWork.CompleteAsync();
        }

        public DateTime? GetLastDate()
        {
            var spec = new SearchCriteriaSpec<SpecificationDaily>();
            spec.ApplyOrderByDescending(c => c.TimeFrame);
            spec.ApplyPaging(0, 1);


            var result = unitOfWork.Repository<SpecificationDaily>().SearchAsync(spec).Result;

            if (result.Result.Any())
                return result.Result.First().TimeFrame;
            else
                return null;

        }
    }
}
