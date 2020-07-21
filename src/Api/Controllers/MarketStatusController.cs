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
    public class MarketStatusController : ControllerBase
    {
        // GET: api/MarketStatus
        [HttpGet]
        public IEnumerable<MarketStatus> Get()
        {
            return new MarketStatus[] {  };
        }

        // GET api/MarketStatus/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }


    }

}
