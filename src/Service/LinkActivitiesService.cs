using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Microsoft.AspNetCore.Mvc;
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
            var date = DateTime.UtcNow;
            DateTime endOfDayFilter;
            if (searchCriteria.TimeFrameSpecificEndTime != null && searchCriteria.TimeFrameSpecificEndTime.HasValue)
                endOfDayFilter = searchCriteria.TimeFrameSpecificEndTime.Value;
            else
                endOfDayFilter = new DateTime(date.Year, date.Month, date.Day, 23, 59, 59);
            DateTime startOfDayFilter = searchCriteria.TimeFrameEnum switch
            {
                TimeFrameEnum.SixHours => date.AddHours(-6),
                TimeFrameEnum.Day => date.AddDays(-1),
                TimeFrameEnum.TwoDays => date.AddDays(-2),
                TimeFrameEnum.FiveDays => date.AddDays(-5),
                _ => date.AddHours(-2),
            };
            var result = await unitOfWork.ReadRepository().GetReportedLinksStatistics(startOfDayFilter, endOfDayFilter, searchCriteria.Skip, searchCriteria.Take, searchCriteria.SpecificationReferenceId, searchCriteria.LinkActivityStatusEnum, searchCriteria.LinkReferenceId, searchCriteria.UserName, searchCriteria.ProviderName, searchCriteria.ProductName, searchCriteria.BrandNames?.FirstOrDefault(), searchCriteria.CategoryNames?.FirstOrDefault(), searchCriteria.OrderByCriteria?.Keyword?.ToString(), searchCriteria.OrderByCriteria?.SortType?.ToString());
            var resultCount = await unitOfWork.ReadRepository().GetReportedLinksStatisticsCount(startOfDayFilter, endOfDayFilter, searchCriteria.SpecificationReferenceId, searchCriteria.LinkActivityStatusEnum, searchCriteria.LinkReferenceId, searchCriteria.UserName, searchCriteria.ProviderName, searchCriteria.ProductName, searchCriteria.BrandNames?.FirstOrDefault(), searchCriteria.CategoryNames?.FirstOrDefault());
            return new SearchResult<LinkStatisticsForReturn>()
            {
                Result = mapResult(result),
                TotalCount = resultCount
            };
        }

        public async Task<ActionResult<SearchResult<LinkForReturn>>> GetReportedLinks(SearchCriteria searchCriteria)
        {
            var spec = new SearchCriteriaSpec<Link>();
            spec.AddInclude(x => x.Specification.Edition.Product.Category);
            spec.AddInclude(x => x.Specification.Edition.Product.Brand);
            spec.AddInclude(x => x.Provider);
            spec.AddInclude(x => x.CreatedBy);
            spec.AddCriteria(x => x.IsReported == true);
            spec.ApplyPaging(searchCriteria.Skip, searchCriteria.Take);

            var result = await unitOfWork.Repository<Link>().SearchAsync(spec);
            return mapper.Map<SearchResult<LinkForReturn>>(result);
        }

        public async Task<ActionResult<SearchResult<LinkForReturn>>> GetDeactivatedLinks(SearchCriteria searchCriteria)
        {
            var spec = new SearchCriteriaSpec<Link>();
            spec.AddInclude(x => x.Specification.Edition.Product.Category);
            spec.AddInclude(x => x.Specification.Edition.Product.Brand);
            spec.AddInclude(x => x.Provider);
            spec.AddCriteria(x => x.IsActive == false);
            spec.ApplyPaging(searchCriteria.Skip, searchCriteria.Take);

            var result = await unitOfWork.Repository<Link>().SearchAsync(spec);
            return mapper.Map<SearchResult<LinkForReturn>>(result);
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

        public async Task<ActionResult<SearchResult<LinkActivityForReturn>>> GetLastActivitiesByLinkId(Guid linkReferenceId)
        {
            var spec = new SearchCriteriaSpec<LinkActivity>();
            spec.ApplyPaging(0, 40);
            spec.AddInclude(x => x.Link);
            //spec.AddInclude(x => x.Status != LinkActivityStatus.Failed_LinkBlocked && x.Status != LinkActivityStatus.Failed_ServerUnavailable);
            spec.AddCriteria(x => x.Link.ReferenceId == linkReferenceId);
            spec.ApplyOrderByDescending(x => x.CreatedDate);
            var result = await unitOfWork.Repository<LinkActivity>().SearchAsync(spec);
            return mapper.Map<SearchResult<LinkActivityForReturn>>(result);
        }
    }
}