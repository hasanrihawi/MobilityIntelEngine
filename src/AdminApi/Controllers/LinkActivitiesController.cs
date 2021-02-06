using System;
using System.Linq;
using System.Threading.Tasks;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(ConfigurationConsts.AuthorizationPolicy)]
    public class LinkActivitiesController : ControllerBase
    {
        private readonly ILinkActivitiesService linkActivitiesService;
        private readonly ICurrentRequestData currentRequestData;
        private readonly ILinksService linksService;

        public LinkActivitiesController(ILinkActivitiesService linkActivitiesService, ILinksService linksService, ICurrentRequestData currentRequestData)
        {
            this.linkActivitiesService = linkActivitiesService;
            this.currentRequestData = currentRequestData;
            this.linksService = linksService;
        }

        [HttpGet]
        [Authorize(Permissions.GetLinkActivity)]
        public async Task<ActionResult<SearchResult<LinkActivityForReturn>>> GetLastActivitiesByLinkId(Guid linkReferenceId, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await linkActivitiesService.GetLastActivitiesByLinkId(linkReferenceId);
        }

        // Post: api/LinkActivities
        [HttpPost]
        [Authorize(Permissions.GetLinkActivity)]
        public async Task<ActionResult<SearchResult<LinkStatisticsForReturn>>> Find(SearchCriteria searchCriteria, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            if (searchCriteria?.SpecificationReferenceId != null && searchCriteria.SpecificationReferenceId.HasValue)
            {
                searchCriteria.TimeFrameEnum = TimeFrameEnum.Day;
                var specLinkActivities = await linkActivitiesService.GetLinksStatistics(searchCriteria);
                var specLinks = await linksService.Find<LinkForReturn>(searchCriteria);
                var resultsFinal = from link in specLinks.Result
                                   join linAc in specLinkActivities.Result
                                   on link.ReferenceId equals linAc.LinkReferenceId into temp
                                   from linAcItem in temp.DefaultIfEmpty()
                                   select new LinkStatisticsForReturn
                                   {
                                       LinkReferenceId = link.ReferenceId,
                                       ProviderName = link.ProviderName,
                                       ProductName = linAcItem == null ? link.ProductName : linAcItem.ProductName,
                                       BrandName = linAcItem == null ? link.BrandName : linAcItem.BrandName,
                                       CategoryName = linAcItem == null ? link.CategoryName : linAcItem.CategoryName,
                                       Url = link.Url,
                                       SpecificationReferenceId = link.SpecificationReferenceId,
                                       SpecificationName = link.SpecificationName,
                                       IsActive = linAcItem == null ? link.IsActive : linAcItem.IsActive,
                                       CreatedDate = linAcItem == null ? link.CreatedDate : linAcItem.CreatedDate,
                                       Status = linAcItem == null ? "N/A" : linAcItem.Status,
                                       ResponseStatus = linAcItem?.ResponseStatus,
                                       LastActivityDate = linAcItem == null ? new DateTime() : linAcItem.LastActivityDate,
                                       ActivityDayInfo = linAcItem == null ? new ActivityDayInfoForReturn()
                                       {
                                           Count = 0,
                                           ActivityDayByStatus = new System.Collections.Generic.List<ActivityDayStatusCountForReturn>()
                                           {
                                               new ActivityDayStatusCountForReturn()
                                               {
                                                   Count=0,
                                                   Status= "N/A"
                                               }
                                           }
                                       } : linAcItem.ActivityDayInfo,
                                   };
                return new SearchResult<LinkStatisticsForReturn>()
                {
                    Result = resultsFinal.ToList(),
                    TotalCount = specLinks.TotalCount,
                };
            }

            return await linkActivitiesService.GetLinksStatistics(searchCriteria);
        }

        // Post: api/LinkActivities/ReportedLinks
        [HttpPost("ReportedLinks")]
        [Authorize(Permissions.GetLinkActivity)]
        public async Task<ActionResult<SearchResult<LinkForReturn>>> ReportedLinks(SearchCriteria searchCriteria, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await linkActivitiesService.GetReportedLinks(searchCriteria);
        }

        // Post: api/LinkActivities/DeactivatedLinks
        [HttpPost("DeactivatedLinks")]
        [Authorize(Permissions.GetLinkActivity)]
        public async Task<ActionResult<SearchResult<LinkForReturn>>> DeactivatedLinks(SearchCriteria searchCriteria, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await linkActivitiesService.GetDeactivatedLinks(searchCriteria);
        }

    }
}
