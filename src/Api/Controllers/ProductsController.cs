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
    public class ProductsController : ControllerBase
    {
        private readonly IProductsService productsService;
        private readonly ICurrentRequestData currentRequestData;

        public ProductsController(IProductsService productsService, ICurrentRequestData currentRequestData)
        {
            this.productsService = productsService;
            this.currentRequestData = currentRequestData;
        }

        // GET: api/Products
        [HttpPost]
        public async Task<ActionResult<SearchResult<ProductForReturn>>> Find(SearchCriteria searchCriteria, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization, null);
            return await productsService.Find<ProductForReturn>(searchCriteria);
        }

        // GET api/Products/5
        [HttpGet("{referenceId}")]
        public async Task<ActionResult<ProductForReturn>> GetByReferenceId(Guid referenceId, [FromHeader] string authorization)
        {
            return await productsService.GetByReferenceId<ProductForReturn>(referenceId);
        }


    }
}
