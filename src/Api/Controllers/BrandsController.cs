using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using com.API.Models.ReturnModel;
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

        // GET: api/Products
        [HttpGet]
        public async Task<ActionResult<List<BrandForReturn>>> Get()
        {
            return await brandsService.GetAll();
        }

        // GET api/Products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BrandForReturn>> Get(string id)
        {
            return await brandsService.GetById(id);
        }


    }
}
