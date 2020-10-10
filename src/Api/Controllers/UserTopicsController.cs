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
    public class UserTopicsController : ControllerBase
    {
        private readonly IUserTopicsService userTopicsService;
        private readonly ICurrentRequestData currentRequestData;

        public UserTopicsController(IUserTopicsService userTopicsService, ICurrentRequestData currentRequestData)
        {
            this.userTopicsService = userTopicsService;
            this.currentRequestData = currentRequestData;
        }

        [HttpPut("{referenceId}")]
        public async Task Add(Guid referenceId, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            await userTopicsService.AddTopic(referenceId);
        }

        [HttpDelete("{referenceId}")]
        public async Task Delete(Guid referenceId, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            await userTopicsService.DeleteTopic(referenceId);
        }


        [HttpGet()]
        public async Task<List<TopicForReturn>> Get([FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await userTopicsService.GetTopicsCurrentUser();
        }
    }
}