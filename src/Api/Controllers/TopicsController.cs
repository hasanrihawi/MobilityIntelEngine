using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(ConfigurationConsts.AuthorizationPolicy)]
    public class TopicsController : ControllerBase
    {

        private readonly ITopicsService topicsService;
        private readonly ICurrentRequestData currentRequestData;

        public TopicsController(ITopicsService topicsService, ICurrentRequestData currentRequestData)
        {
            this.topicsService = topicsService;
            this.currentRequestData = currentRequestData;
        }

        //// GET: api/Topics
        //[HttpPost]
        //public async Task<ActionResult<SearchResult<TopicForReturn>>> Get(SearchCriteria searchCriteria)
        //{
        //    return await topicsService.Find<TopicForReturn>(searchCriteria);
        //}

        [HttpGet("summary/{topicName}")]
        public async Task<SummaryTopicForReturn> Get(string topicName, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await topicsService.GetSummaryTopic(topicName);
        }
    }
}