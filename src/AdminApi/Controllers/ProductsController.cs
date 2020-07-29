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
    //[Authorize(ConfigurationConsts.AuthorizationPolicy)]
    public class ProductsController : ControllerBase
    {
        private readonly IProductsService productsService;

        public ProductsController(IProductsService productsService)
        {
            this.productsService = productsService;
        }

        // GET: api/Products
        [HttpPost]
        public async Task<ActionResult<SearchResult<ProductForReturn>>> Find(SearchCriteria searchCriteria)
        {
            return await productsService.Find<ProductForReturn>(searchCriteria);
        }

        // GET api/Products/5
        [HttpGet("{referenceId}")]
        public async Task<ActionResult<ProductForReturn>> GetByReferenceId(Guid referenceId)
        {
            return await productsService.GetByReferenceId<ProductForReturn>(referenceId);
        }

        // POST api/Products
        [HttpPost("{referenceId}")]
        public async Task<ActionResult<ProductForReturn>> Update(Guid referenceId,ProductForReturn productForReturn)
        {
            return await productsService.Update<ProductForReturn>(productForReturn);
        }

        // Put api/Products
        [HttpPut]
        public async Task<ActionResult<ProductForReturn>> Add(ProductForAdd productForAdd)
        {
            return await productsService.Add(productForAdd);
        }

        // Delete api/Products/5
        [HttpDelete("{referenceId}")]
        public async Task Delete(Guid referenceId)
        {
            await productsService.Delete(referenceId);
        }


    }
}
