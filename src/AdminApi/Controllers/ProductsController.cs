using System;
using System.Collections.Generic;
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
    //[Authorize(ConfigurationConsts.AuthorizationPolicy)]
    public class ProductsController : ControllerBase
    {
        private readonly IProductsService productsService;
        private readonly ICurrentRequestData currentRequestData;

        public ProductsController(IProductsService productsService, ICurrentRequestData currentRequestData)
        {
            this.productsService = productsService;
            this.currentRequestData = currentRequestData;
        }

        // Post: api/Products
        [HttpPost]
        [Authorize(Permissions.GetProduct)]
        public async Task<ActionResult<SearchResult<ProductForReturn>>> Find(SearchCriteria searchCriteria, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await productsService.Find<ProductForReturn>(searchCriteria);
        }

        // Post: api/Products
        [HttpPost("FindProductsIncludingHealth")]
        [Authorize(Permissions.GetProduct)]
        public async Task<ActionResult<SearchResult<ProductWithHealthForReturn>>> FindProductsIncludingHealth(SearchCriteria searchCriteria, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await productsService.FindProductsIncludingHealth(searchCriteria);
        }


        // GET api/Products/5
        [HttpGet("{referenceId}")]
        [Authorize(Permissions.GetProduct)]
        public async Task<ActionResult<ProductForReturn>> GetByReferenceId(Guid referenceId)
        {
            var result = await productsService.GetByReferenceId<ProductForReturn>(referenceId);
            if (result == null)
                return NotFound();
            return result;
        }

        // GET api/Products/5
        [HttpGet("{referenceId}/details")]
        [Authorize(Permissions.GetProduct)]
        public async Task<ActionResult<ProductDetailsForReturn>> GetProductDetailsByReferenceId(Guid referenceId)
        {
            var result = await productsService.GetProductDetailsByReferenceId(referenceId);
            if (result == null)
                return NotFound();
            return result;
        }

        // Put api/Products
        [HttpPut]
        [Authorize(Permissions.WriteProduct)]
        public async Task<ActionResult<ProductForReturn>> Add(ProductForAdd productForAdd)
        {
            return await productsService.Add(productForAdd);
        }

        // Delete api/Products/5
        [HttpDelete("{referenceId}")]
        [Authorize(Permissions.DeleteProduct)]
        public async Task Delete(Guid referenceId, ProductForDelete productForDelete)
        {
            await productsService.MarkAsDeletedAllProductTreeAsync(referenceId, productForDelete);
        }

        [HttpPost("{referenceId}/Rename")]
        [Authorize(Permissions.WriteProduct)]
        public async Task<ActionResult<ProductForReturn>> Rename(Guid referenceId, ProductForRename productForRename)
        {
            return await productsService.Rename(referenceId, productForRename);
        }
    }
}