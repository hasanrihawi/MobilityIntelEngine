using System;
using System.Threading.Tasks;
using com.API.Models.BrandForAdd;
using com.API.Models.ReturnModel;
using com.API.Models.SearchModel;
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
            return await brandsService.GetAll<BrandForReturn>();
        }

        // GET api/Brands/5
        [HttpGet("{referenceId}")]
        public async Task<ActionResult<BrandForReturn>> GetByReferenceId(Guid referenceId)
        {
            return await brandsService.GetByReferenceId<BrandForReturn>(referenceId);
        }

        // POST api/Brands
        [HttpPost]
        public async Task<ActionResult<BrandForReturn>> Update(BrandForReturn brandForReturn)
        {
            return await brandsService.Update<BrandForReturn>(brandForReturn);
        }

        // Put api/Brands
        [HttpPut]
        public async Task<ActionResult<BrandForReturn>> Add(BrandForAdd brandForAdd)
        {
            return await brandsService.Add<BrandForReturn, BrandForAdd>(brandForAdd);
        }

        // Delete api/Brands/5
        [HttpDelete("{referenceId}")]
        public async Task Delete(Guid referenceId)
        {
            await brandsService.Delete(referenceId);
        }

    }
}
