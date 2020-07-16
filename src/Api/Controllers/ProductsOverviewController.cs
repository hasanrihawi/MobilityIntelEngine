using System.Collections.Generic;
using System.Threading.Tasks;
using com.API.Models.ReturnModel;
using com.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsOverviewController : ControllerBase
    {
        private readonly IProductsOverviewService productsOverviewService;

        public ProductsOverviewController(IProductsOverviewService productsOverviewService)
        {
            this.productsOverviewService = productsOverviewService;

        }

        // GET: api/Products
        [HttpGet]
        public async Task<ActionResult<List<ProductOverviewForReturn>>> Get()
        {
            return await productsOverviewService.Get();
        }

        // GET api/Products/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

    }
}
