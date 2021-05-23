using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(ConfigurationConsts.AuthorizationPolicy)]
    public class UserBlockController : ControllerBase
    {
        private readonly IUserBlockService userBlockService;
        private readonly ICurrentRequestData currentRequestData;

        public UserBlockController(IUserBlockService userBlockService, ICurrentRequestData currentRequestData)
        {
            this.userBlockService = userBlockService;
            this.currentRequestData = currentRequestData;
        }


        [HttpPost]
        public async Task Add(Guid referenceId, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            await userBlockService.Block(referenceId);
        }


        [HttpDelete]
        public async Task Delete(Guid referenceId, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            await userBlockService.Unblock(referenceId);
        }

        [HttpGet()]
        public async Task<List<UserBriefForReturn>> GetFollowing([FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await userBlockService.GetBlocks();
        }
    }
}
