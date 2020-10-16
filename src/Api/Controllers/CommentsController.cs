using System;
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
    public class CommentsController : ControllerBase
    {
        private readonly ICommentsService commentsService;
        private readonly ICurrentRequestData currentRequestData;

        public CommentsController(ICommentsService commentsService, ICurrentRequestData currentRequestData)
        {
            this.commentsService = commentsService;
            this.currentRequestData = currentRequestData;
        }

        [HttpPut]
        public async Task<ActionResult<CommentForReturn>> Add(CommentForAdd commentForAdd, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await commentsService.AddComment(commentForAdd);
        }

        [HttpDelete("{referenceId}")]
        public async Task Delete(Guid referenceId, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            await commentsService.DeleteComment(referenceId);
        }

        [HttpPost]
        public async Task<ActionResult<CommentForReturn>> Update(CommentForReturn commentForAdd, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await commentsService.UpdateCommnet(commentForAdd);
        }
    }
}