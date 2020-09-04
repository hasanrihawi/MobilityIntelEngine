using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using LinqKit;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace com.Service
{
    public class EditionDailyService : BaseService<EditionDaily>, IEditionDailyService
    {
        public EditionDailyService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public async Task<List<EditionDailyForReturn>> GetByIds(Guid[] editionReferenceIds, DailyTimeFrameEnum timeFrameCriteria)
        {
            var finalResults = new List<EditionDailyForReturn>();
            var spec = new SearchCriteriaSpec<EditionDaily>();
            spec.AddInclude(x => x.Edition);
            spec.ApplyOrderBy(x => x.TimeFrame);

            Expression<Func<EditionDaily, bool>> editionsCondition = c => false;
            foreach (var id in editionReferenceIds)
                editionsCondition = editionsCondition.Or(c => c.Edition.ReferenceId == id);
            spec.AddCriteria(editionsCondition);

            var utcNow = DateTime.UtcNow;
            switch (timeFrameCriteria)
            {
                case DailyTimeFrameEnum.OneMonth:
                    utcNow = utcNow.AddMonths(-1);
                    spec.AddCriteria(x => x.TimeFrame > new DateTime(utcNow.Year, utcNow.Month, utcNow.Day));
                    break;
                case DailyTimeFrameEnum.SixMonths:
                    utcNow = utcNow.AddMonths(-6);
                    spec.AddCriteria(x => x.TimeFrame > new DateTime(utcNow.Year, utcNow.Month, utcNow.Day));
                    break;
                case DailyTimeFrameEnum.OneYear:
                    utcNow = utcNow.AddYears(-1);
                    spec.AddCriteria(x => x.TimeFrame > new DateTime(utcNow.Year, utcNow.Month, utcNow.Day));
                    break;
                case DailyTimeFrameEnum.FiveYears:
                    utcNow = utcNow.AddYears(-5);
                    spec.AddCriteria(x => x.TimeFrame > new DateTime(utcNow.Year, utcNow.Month, utcNow.Day));
                    break;
                case DailyTimeFrameEnum.Max:
                default:
                    break;
            }

            var queryResult = await unitOfWork.Repository<EditionDaily>().SearchAsync(spec);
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
                finalResults.Add(new EditionDailyForReturn
                {
                    EditionReferenceId = res.ReferenceId,
                    EditionName = res.EditionName,
                    Values = mapper.Map<List<EditionDailyItem>>(res.Values)
                });
            }

            return finalResults;
        }

        public override Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            throw new NotImplementedException();
        }

        public async Task AddRang(List<EditionDaily> objs)
        {
            await unitOfWork.Repository<EditionDaily>().BulkInsert(objs);
            await unitOfWork.CompleteAsync();
        }

        public DateTime? GetLastDate()
        {
            var spec = new SearchCriteriaSpec<EditionDaily>();
            spec.ApplyOrderByDescending(c => c.TimeFrame);
            spec.ApplyPaging(0, 1);

            var result = unitOfWork.Repository<EditionDaily>().SearchAsync(spec).Result;

            if (result.Result.Any())
                return result.Result.First().TimeFrame;
            else
                return null;
        }
    }
}
