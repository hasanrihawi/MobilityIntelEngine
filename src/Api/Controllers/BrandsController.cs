using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using com.API.Models.ReturnModel;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsController : ControllerBase
    {
        // GET: api/Products
        [HttpGet]
        public IEnumerable<BrandForReturn> Get()
        {
            return new BrandForReturn[] {  };
        }

        // GET api/Products/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }


    }
}
