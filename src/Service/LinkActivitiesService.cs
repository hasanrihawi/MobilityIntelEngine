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

        public async Task<SearchResult<LinkStatisticsForReturn>> GetLinksStatistics(SearchCriteria searchCriteria)
        {
            if (searchCriteria?.DayFilter == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.MandatoryFieldsNotProvided);

            var dayFilter = searchCriteria.DayFilter.Value;
            var startOfDayFilter = new DateTime(dayFilter.Year, dayFilter.Month, dayFilter.Day);
            var endOfDayFilter = new DateTime(dayFilter.Year, dayFilter.Month, dayFilter.Day, 23, 59, 59);

            var result = await unitOfWork.ReadRepository().GetReportedLinksStatistics(startOfDayFilter, endOfDayFilter, searchCriteria.Skip, searchCriteria.Take, searchCriteria.SpecificationReferenceId);
            var resultCount = await unitOfWork.ReadRepository().GetReportedLinksStatisticsCount(startOfDayFilter, endOfDayFilter, searchCriteria.SpecificationReferenceId);
            return new SearchResult<LinkStatisticsForReturn>()
            {
                Result = mapResult(result),
                TotalCount = resultCount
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