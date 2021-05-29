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
    public class UserFollowingController : ControllerBase
    {
        private readonly IUserFollowingService userFollowingService;
        private readonly ICurrentRequestData currentRequestData;

        public UserFollowingController(IUserFollowingService userFollowingService, ICurrentRequestData currentRequestData)
        {
            this.userFollowingService = userFollowingService;
            this.currentRequestData = currentRequestData;
        }


        [HttpPost]
        public async Task Add(Guid referenceId, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            await userFollowingService.Follow(referenceId);
        }


        [HttpDelete]
        public async Task Delete(Guid referenceId, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            await userFollowingService.Unfollow(referenceId);
        }


        [HttpGet("Following")]
        public async Task<List<UserBriefForReturn>> GetFollowing([FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await userFollowingService.GetFollowings();
        }

        [HttpGet("Following/{search}")]
        public async Task<List<UserBriefForReturn>> GetFollowing(string search, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await userFollowingService.GetFollowings(search);
        }

        [HttpGet("Followers")]
        public async Task<List<UserBriefForReturn>> GetFollowers([FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await userFollowingService.GetFollowers();
        }
    }
}
