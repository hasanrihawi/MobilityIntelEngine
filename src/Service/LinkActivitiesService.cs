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
    public class LinkActivitiesService : BaseService<LinkActivity>, ILinkActivitiesService
    {
        public LinkActivitiesService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<LinkActivity>();

            var result = await unitOfWork.Repository<LinkActivity>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }

        public async Task<SearchResult<TReturn>> GetSpecificationLinksWithCurrentDayActivitiesInfo<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<LinkActivity>();
            spec.AddInclude(x => x.Link.Specification);
            spec.AddInclude(x => x.Link.Provider);

            if (searchCriteria?.SpecificationReferenceId == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.MandatoryFieldsNotProvided);

            spec.AddCriteria(x => x.Link.Specification.ReferenceId == searchCriteria.SpecificationReferenceId);

            var utcNow = DateTime.UtcNow;
            var startOfToday = new DateTime(utcNow.Year, utcNow.Month, utcNow.Day);
            spec.AddCriteria(x => x.CreatedDate > startOfToday);

            var result = await unitOfWork.Repository<LinkActivity>().SearchAsync(spec);

            var groupedResults =
                result.Result
                    .GroupBy(c => new
                    {
                        c.Link,
                    })
                    .Select(gd => new LinkStatisticsForReturn
                    {
                        LinkReferenceId = gd.Key.Link.ReferenceId,
                        ProviderName = gd.Key.Link.Provider.Name,
                        Url = gd.Key.Link.URL,
                        IsActive = gd.Key.Link.IsActive,
                        CreatedDate = gd.Key.Link.CreatedDate,
                        Status = gd.ToList().OrderByDescending(x => x.CreatedDate).FirstOrDefault()?.Status.ToString(),
                        ResponseStatus = gd.ToList().OrderByDescending(x => x.CreatedDate).FirstOrDefault()?.ResponseStatus,
                        LastActivityDate = gd.ToList().OrderByDescending(x => x.CreatedDate).FirstOrDefault()?.CreatedDate,
                        ActivityDayInfo = getActivityDayInfo(gd.ToList(), startOfToday),
                    }).ToList();
            var finalResult = new SearchResult<LinkStatisticsForReturn>()
            {
                Result = groupedResults,
                TotalCount = groupedResults.Count
            };

            return mapper.Map<SearchResult<TReturn>>(finalResult);
        }
        private ActivityDayInfoForReturn getActivityDayInfo(List<LinkActivity> list, DateTime startOfToday)
        {
            return new ActivityDayInfoForReturn()
            {
                Count = list.Count,
                TimeFrame = startOfToday,
                ActivityDayByStatus = getActivityDayStatusCount(list)
            };
        }

        private List<ActivityDayStatusCountForReturn> getActivityDayStatusCount(List<LinkActivity> list)
        {
            return list.GroupBy(c => new
            {
                c.Status,
            })
            .Select(gd => new ActivityDayStatusCountForReturn
            {
                Status = gd.Key.Status.ToString(),
                Count = gd.ToList().Count,
            }).ToList();
        }

        public async Task<SearchResult<LinkStatisticsForReturn>> GetReportedLinksStatisticsForSpecificDay(SearchCriteria searchCriteria)
        {
            if (searchCriteria?.DayFilter == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.MandatoryFieldsNotProvided);

            var dayFilter = searchCriteria.DayFilter.Value;
            var startOfDayFilter = new DateTime(dayFilter.Year, dayFilter.Month, dayFilter.Day);
            var endOfDayFilter = new DateTime(dayFilter.Year, dayFilter.Month, dayFilter.Day, 23, 59, 59);

            var result = await unitOfWork.ReadRepository().GetReportedLinksStatistics(startOfDayFilter, endOfDayFilter, searchCriteria.Skip, searchCriteria.Take);
            return new SearchResult<LinkStatisticsForReturn>()
            {
                Result = mapResult(result),
                TotalCount = result.Count
            };
        }

        private List<LinkStatisticsForReturn> mapResult(List<LinkStatistics> result)
        {
            List<LinkStatisticsForReturn> resForReturn = new List<LinkStatisticsForReturn>();
            foreach (var resItem in result)
            {
                var resItemForReturn = mapper.Map<LinkStatisticsForReturn>(resItem);
                resForReturn.Add(resItemForReturn);
            }
            return resForReturn;
        }
    }
}