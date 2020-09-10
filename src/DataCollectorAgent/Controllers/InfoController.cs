using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using com.API.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace DataCollectorAgentApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InfoController : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            return Ok(new {
                            StartedAt = Statistics.StartedAt,
                            HitDataAgentCounts = Statistics.HitDataAgentCounts, 
                            OverviewBlocks = Statistics.OverviewBlocks,
                            OverviewSuccess = Statistics.OverviewSuccess,
                    });
        }
    }
}