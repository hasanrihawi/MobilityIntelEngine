using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using com.API.Utilities;
using com.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DataCollectorAgentApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InfoController : ControllerBase
    {
        private readonly IDataCollectorAgentService dataCollectorAgentService;

        public InfoController(IDataCollectorAgentService dataCollectorAgentService)
        {
            this.dataCollectorAgentService = dataCollectorAgentService;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            return Ok(new
            {
                CurrentTime = DateTime.UtcNow,
                ServiceStatus = dataCollectorAgentService.CanRunNow() ? "Active (in-market)" : "Sleep (out-of-market)",
                StartedAt = Statistics.StartedAt,
                Overview = new
                {
                    OverviewBlocks = Statistics.OverviewBlocks,
                    OverviewSuccess = Statistics.OverviewSuccess,
                    HitDataAgentCounts = Statistics.HitDataAgentCounts,
                },

                LastOverview = new
                {
                    LastRunAt = Statistics.LastRunAt,
                    OverviewBlocks = Statistics.LastOverviewBlocks,
                    OverviewSuccess = Statistics.LastOverviewSuccess,
                },
            });
        }
    }
}