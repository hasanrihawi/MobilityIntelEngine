using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using com.API.Models;
using com.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsDailyController : ControllerBase
    {
        private readonly IBrandsDailyService brandsDailyService;

        public BrandsDailyController(IBrandsDailyService brandsDailyService)
        {
            this.brandsDailyService = brandsDailyService;
        }

        // GET: api/BrandsDaily
        [HttpGet]
        public async Task<ActionResult<List<BrandsDailyForReturn>>> GetBrandsInfoByDay([FromQuery] DateTime dayDateTime)
        {
            return await brandsDailyService.GetByIds(dayDateTime);
        }

    }
}