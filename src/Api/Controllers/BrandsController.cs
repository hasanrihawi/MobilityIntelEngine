using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using com.API.Models.ReturnModel;
using com.API.Models.SearchModel;
using com.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Service.DataAccess.Model;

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
            return await brandsService.GetAll();
        }

        // GET api/Brands/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BrandForReturn>> GetByReferenceId(Guid id)
        {
            return await brandsService.GetByReferenceId(id);
        }


    }
}
