using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(ConfigurationConsts.AuthorizationPolicy)]
    public class LinksController : ControllerBase
    {
        private readonly IDataCollectorAgentService agentService;
        private readonly ILinksService linksService;
        private readonly ICurrentRequestData currentRequestData;

        public LinksController(IDataCollectorAgentService agentService, ILinksService linksService, ICurrentRequestData currentRequestData)
        {
            this.agentService = agentService;
            this.linksService = linksService;
            this.currentRequestData = currentRequestData;
        }

        // Post: api/Links
        [HttpPost]
        [Authorize(Permissions.GetLink)]
        public async Task<ActionResult<SearchResult<LinkForReturn>>> Find(SearchCriteria searchCriteria, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await linksService.Find<LinkForReturn>(searchCriteria);
        }

        // Put api/Links
        [HttpPut]
        [Authorize(Permissions.WriteLink)]
        public async Task<ActionResult<LinkAddedResult>> Add(LinkForAdd linkForAdd, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await linksService.Add(linkForAdd);
        }

        // Delete api/Links/5
        [HttpDelete("{referenceId}")]
        [Authorize(Permissions.DeleteLink)]
        public async Task Delete(Guid referenceId, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            await linksService.MarkAsDeletedAsync(referenceId);
        }

        [HttpPost("{referenceId}/Report")]
        public async Task<ActionResult> ReportLink(Guid referenceId)
        {
            var agentResult = await linksService.ReportLink(referenceId);
            return Ok(agentResult);
        }

        [HttpPost("{referenceId}/ForceRead")]
        public async Task<ActionResult> ForceRead(Guid referenceId)
        {
            var agentResult = await linksService.ForceRead(referenceId);
            return Ok(agentResult);
        }

        [HttpPost("{referenceId}")]
        public async Task<ActionResult> ProcessLinkByReferenceId(string referenceId)
        {
            var agentResult = await agentService.ProcessLinkByReferenceId(referenceId);


            return Ok(agentResult);
        }


        [HttpPut("Process")]
        public async Task<ActionResult> ProcessURl(string url)
        {
            var agentResult = await agentService.ProcessURL(System.Web.HttpUtility.UrlDecode(url));

            return Ok(agentResult);
        }


        [HttpGet("FailedLinksCount")]
        public async Task<ActionResult<int>> FailedLinksCount(int duration)
        {
            if (duration < 3 || duration > 20)
                return BadRequest("duration should be between 3 and 20");

            var result = await linksService.FailedLinksCount(duration);
            return Ok(result);
        }

        [HttpPost("FailedLinksDeactivate")]
        public async Task<ActionResult<int>> FailedLinksDeactivate(int duration)
        {
            if (duration < 3 || duration > 20)
                return BadRequest("duration should be between 3 and 20");

            var result = await linksService.FailedLinksDeactivate(duration);
            return Ok(result);
        }


        [HttpPut("Status")]
        [Authorize(Permissions.GetLink)]
        public async Task<ActionResult<List<LinksStatusForReturn>>> LinksStatus(LinksStatusCriteria criteria)
        {
            var result = await linksService.GetLinkStatus(criteria);
            return Ok(result);
        }
    }
}
