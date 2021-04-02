using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(ConfigurationConsts.AuthorizationPolicy)]
    public class ReactionsController : ControllerBase
    {
        private readonly IReactionService reactionService;
        private readonly ICurrentRequestData currentRequestData;

        public ReactionsController(IReactionService reactionService, ICurrentRequestData currentRequestData)
        {
            this.reactionService = reactionService;
            this.currentRequestData = currentRequestData;
        }

        [HttpPost("post/{postReferenceId}/like")]
        public async Task AddLike(Guid postReferenceId, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            await reactionService.AddLike(postReferenceId);
        }


        [HttpDelete("post/{postReferenceId}/like")]
        public async Task DeleteLike(Guid postReferenceId, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            await reactionService.DeleteLike(postReferenceId);
        }

        [HttpGet("post/{postReferenceId}")]
        public async Task<ActionResult<SearchResult<ReactionForReturn>>> GetReactions(Guid postReferenceId, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await reactionService.GetReactionsByPostReferenceId(postReferenceId);
        }
    }
}
