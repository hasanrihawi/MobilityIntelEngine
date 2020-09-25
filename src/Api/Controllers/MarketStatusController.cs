using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(ConfigurationConsts.AuthorizationPolicy)]
    public class MarketStatusController : ControllerBase
    {
        private readonly IMarketService marketService;

        public MarketStatusController(IMarketService marketService)
        {
            this.marketService = marketService;
        }

        // GET: api/MarketStatus
        [HttpGet]
        public async Task<ActionResult<MarketForReturn>> Get()
        {
            var results = await marketService.Find<MarketForReturn>();
            return results.Result[0];
        }
    }

}
