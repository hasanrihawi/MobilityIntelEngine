using System;
using System.Threading.Tasks;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(ConfigurationConsts.AuthorizationPolicy)]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoriesService categoriesService;

        public CategoriesController(ICategoriesService categoriesService)
        {
            this.categoriesService = categoriesService;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<ActionResult<SearchResult<CategoryForReturn>>> Get()
        {
            return await categoriesService.Find<CategoryForReturn>();
        }

        // GET api/Categories/5
        [HttpGet("{referenceId}")]
        public async Task<ActionResult<CategoryForReturn>> GetByReferenceId(Guid referenceId)
        {
            return await categoriesService.GetByReferenceId<CategoryForReturn>(referenceId);
        }


    }
}
