using System;
using System.Collections.Generic;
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
    public class UserTopicsController : ControllerBase
    {
        private readonly IUserTopicsService userTopicsService;
        private readonly ICurrentRequestData currentRequestData;

        public UserTopicsController(IUserTopicsService userTopicsService, ICurrentRequestData currentRequestData)
        {
            this.userTopicsService = userTopicsService;
            this.currentRequestData = currentRequestData;
        }

        [HttpPut]
        public async Task Add(string topicName, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            await userTopicsService.AddTopic(topicName);
        }

        [HttpPost]
        public async Task Add(List<string> topics, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            await userTopicsService.AddTopics(topics);
        }

        [HttpDelete]
        public async Task Delete(string topicName, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            await userTopicsService.DeleteTopic(topicName);
        }


        [HttpGet()]
        public async Task<List<TopicForReturn>> Get([FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await userTopicsService.GetTopicsCurrentUser();
        }
    }
}