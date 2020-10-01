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
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoriesService categoriesService;
        private readonly ICurrentRequestData currentRequestData;

        public CategoriesController(ICategoriesService categoriesService, ICurrentRequestData currentRequestData)
        {
            this.categoriesService = categoriesService;
            this.currentRequestData = currentRequestData;
        }

        // Post: api/Categories
        [HttpPost]
        //[Authorize(Permissions.GetBrands)]
        public async Task<ActionResult<SearchResult<CategoryForReturn>>> Find(SearchCriteria searchCriteria, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await categoriesService.Find<CategoryForReturn>(searchCriteria);
        }

        // GET api/Categories/5
        [HttpGet("{referenceId}")]
        //[Authorize(Permissions.GetBrands)]
        public async Task<ActionResult<CategoryForReturn>> GetByReferenceId(Guid referenceId)
        {
            SearchCriteria searchCriteria = new SearchCriteria()
            {
                ReferenceId = referenceId,
                IsEditionAttribute = false,
            };
            var result = await categoriesService.Find<CategoryForReturn>(searchCriteria);
            return result.Result[0];
        }

        //// POST api/Categories
        //[HttpPost]
        //public async Task<ActionResult<CategoryForReturn>> Update(CategoryForReturn categoryForReturn)
        //{
        //    return await categoriesService.Update<CategoryForReturn>(categoryForReturn);
        //}

        // Put api/Categories
        [HttpPut]
        //[Authorize(Permissions.WriteCategories)]
        public async Task<ActionResult<CategoryForReturn>> Add(CategoryForAdd categoryForAdd)
        {
            return await categoriesService.Add<CategoryForReturn, CategoryForAdd>(categoryForAdd);
        }

        // Delete api/Categories/5
        [HttpDelete("{referenceId}")]
        //[Authorize(Permissions.DeleteCategories)]
        public async Task Delete(Guid referenceId)
        {
            await categoriesService.Delete(referenceId);
        }

    }
}
