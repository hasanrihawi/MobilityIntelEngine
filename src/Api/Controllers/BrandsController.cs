using System;
using System.Threading.Tasks;
using com.API.Models;
using com.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsController : ControllerBase
    {
        private readonly IBrandsService brandsService;

        public BrandsController(IBrandsService brandsService)
        {
            this.brandsService = brandsService;
        }

        // GET: api/Brands
        [HttpGet]
        public async Task<ActionResult<SearchResult<BrandForReturn>>> Get()
        {
            return await brandsService.Find<BrandForReturn>();
        }

        // GET api/Brands/5
        [HttpGet("{referenceId}")]
        public async Task<ActionResult<BrandForReturn>> GetByReferenceId(Guid referenceId)
        {
            #region should be delete
            var brand = await brandsService.GetByReferenceId<BrandForReturn>(referenceId);
            brand.Name += "+"; 
            await brandsService.Update(brand); 

            #endregion


            return await brandsService.GetByReferenceId<BrandForReturn>(referenceId);
        }


    }
}
