using System.Collections.Generic;
using System.Threading.Tasks;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    /// <summary>
    /// Tags are suggested topics (like Brands, categories and produacts name)
    /// which are cached in memory
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(ConfigurationConsts.AuthorizationPolicy)]
    public class TagsController : ControllerBase
    {

        private readonly ITagsService tagsService;

        public TagsController(ITagsService tagsService)
        {
            this.tagsService = tagsService;
        }

        // GET: api/Topics
        [HttpGet]
        public async Task<ActionResult<List<string>>> Get(string tagName)
        {
            return await tagsService.GetByTagName(tagName);
        }
    }
}