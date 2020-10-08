using System;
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

        public LinkActivitiesController(ILinkActivitiesService linkActivitiesService, ICurrentRequestData currentRequestData)
        {
            this.linkActivitiesService = linkActivitiesService;
            this.currentRequestData = currentRequestData;
        }

        // Post: api/LinkActivities
        [HttpPost]
        [Authorize(Permissions.GetLinkActivity)]
        public async Task<ActionResult<SearchResult<LinkStatisticsForReturn>>> Find(SearchCriteria searchCriteria, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            if (searchCriteria?.DayFilter == null)
                searchCriteria.DayFilter = DateTime.UtcNow.Date;

            var result = await linkActivitiesService.GetLinksStatistics(searchCriteria);
            if (result.TotalCount == 0)
            {
                searchCriteria.DayFilter = DateTime.UtcNow.AddDays(-1);
                return await linkActivitiesService.GetLinksStatistics(searchCriteria);
            }
            else
                return result;
        }
    }
}
