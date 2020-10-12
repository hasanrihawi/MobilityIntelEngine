using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using com.API.Models;
using com.API.Utilities;
using com.Service.Interfaces;
using com.Shared.Core.AppSettings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgentsController : ControllerBase
    {
        private readonly IDataCollectorAgentService agentService;
        private readonly AppSettings appSettings;

        public AgentsController(IDataCollectorAgentService agentService, IOptions<AppSettings> options)
        {
            this.agentService = agentService;
            this.appSettings = options.Value;
        }

        [HttpPost]
        public async Task<ActionResult> Run()
        {
            var agentResult = await agentService.Process();

            Statistics.SetNewBlocks(agentResult.ProviderBlocked);
            Statistics.SetSuccess(agentResult.ProviderSuccess);
            Statistics.IncrementHitDataAgent();
            return Ok();
        }

        [HttpPost("{referenceId}")]
        public async Task<ActionResult> ProcessLinkByReferenceId(string referenceId)
        {
            var agentResult = await agentService.ProcessLinkByReferenceId(referenceId);


            return Ok(agentResult);
        }


        [HttpPut("{url}")]
        public async Task<ActionResult> ProcessURl(string url)
        {
            var agentResult = await agentService.ProcessURL(System.Web.HttpUtility.UrlDecode(url));

            return Ok(agentResult);
        }

    }
}