using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using com.API.Models.ReturnModel;
using com.API.Models.SearchModel;
using com.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Operations;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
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
            return await categoriesService.GetAll();
        }

        // GET api/Categories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryForReturn>> GetByReferenceId(Guid id)
        {
            return await categoriesService.GetByReferenceId(id);
        }


    }
}
