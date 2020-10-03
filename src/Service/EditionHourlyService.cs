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
using System.Linq.Expressions;
using System.Threading.Tasks;
using LinqKit;
using com.Service.DataCalculatorAgent;

namespace com.Service
{
    public class EditionHourlyService : BaseService<EditionHourly>, IEditionHourlyService
    {
        public EditionHourlyService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public async Task<List<EditionHourlyForReturn>> GetByIds(Guid[] editionReferenceIds, HourlyTimeFrameEnum timeFrameCriteria)
        {
            var finalResults = new List<EditionHourlyForReturn>();
            var spec = new SearchCriteriaSpec<EditionHourly>();
            spec.AddInclude(x => x.Edition);
            spec.ApplyOrderBy(x => x.TimeFrame);

            Expression<Func<EditionHourly, bool>> editionsCondition = c => false;
            foreach (var id in editionReferenceIds)
                editionsCondition = editionsCondition.Or(c => c.Edition.ReferenceId == id);
            spec.AddCriteria(editionsCondition);

            var market = await unitOfWork.Repository<Market>().GetByIdAsync(1);

            var utcNow = DateTime.UtcNow.CurrentUTC();
            switch (timeFrameCriteria)
            {
                case HourlyTimeFrameEnum.FiveDays:
                    utcNow = utcNow.AddDays(-5);
                    spec.AddCriteria(x => x.TimeFrame > new DateTime(utcNow.Year, utcNow.Month, utcNow.Day));
                    break;
                case HourlyTimeFrameEnum.Day:
                default:
                    if (utcNow.Hour <= market.OpenAt.Hours)
                        utcNow = utcNow.AddDays(-1);
                    spec.AddCriteria(x => x.TimeFrame > new DateTime(utcNow.Year, utcNow.Month, utcNow.Day));
                    break;
            }

            var queryResult = await unitOfWork.Repository<EditionHourly>().SearchAsync(spec);
            var groupedResults =
                queryResult.Result
                    .GroupBy(c => new
                    {
                        c.Edition.ReferenceId,
                        c.Edition.Name,
                    })
                    .Select(gd => new
                    {
                        gd.Key.ReferenceId,
                        EditionName = gd.Key.Name,
                        Values = gd.ToList(),
                    });

            foreach (var res in groupedResults)
            {
                finalResults.Add(new EditionHourlyForReturn
                {
                    EditionReferenceId = res.ReferenceId,
                    EditionName = res.EditionName,
                    Values = mapper.Map<List<EditionHourlyItem>>(res.Values)
                });
            }

            return finalResults;
        }

        public override Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            throw new NotImplementedException();
        }

        public async Task AddRang(List<EditionHourly> objs)
        {
            await unitOfWork.Repository<EditionHourly>().BulkInsert(objs);
            await unitOfWork.CompleteAsync();
        }

        public DateTime? GetLastDate()
        {
            var spec = new SearchCriteriaSpec<EditionHourly>();
            spec.ApplyOrderByDescending(c => c.TimeFrame);
            spec.ApplyPaging(0, 1);

            var result = unitOfWork.Repository<EditionHourly>().SearchAsync(spec).Result;

            if (result.Result.Any())
                return result.Result.First().TimeFrame;
            else
                return null;
        }
    }
}
