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
    [Authorize(ConfigurationConsts.AuthorizationPolicy)]
    public class PostsController : ControllerBase
    {
        private readonly IPostsService postsService;
        private readonly ICurrentRequestData currentRequestData;

        public PostsController(IPostsService postsService, ICurrentRequestData currentRequestData)
        {
            this.postsService = postsService;
            this.currentRequestData = currentRequestData;
        }

        // GET: api/Posts
        [HttpGet]
        public async Task<ActionResult<SearchResult<PostForReturn>>> Get([FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await postsService.GetUserPosts();
        }

        // GET api/Posts/5
        [HttpGet("{referenceId}")]
        public async Task<ActionResult<PostForReturn>> GetByReferenceId(Guid referenceId, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await postsService.GetByReferenceId(referenceId);
        }

        // GET: api/Posts
        [HttpPost]
        public async Task<ActionResult<SearchResult<PostForReturn>>> Find(SearchCriteria searchCriteria, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await postsService.Find<PostForReturn>(searchCriteria);
        }

        // Put api/Posts
        [HttpPut]
        public async Task<ActionResult<PostForReturn>> Add(PostForAdd postForAdd, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await postsService.Add(postForAdd);
        }

        // Delete api/Posts/5
        [HttpDelete("{referenceId}")]
        public async Task Delete(Guid referenceId, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            await postsService.DeleteMyPost(referenceId);
        }
    }
}