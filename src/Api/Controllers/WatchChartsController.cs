using System;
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
    [Authorize(ConfigurationConsts.AuthorizationPolicy)]
    public class WatchChartsController : ControllerBase
    {
        private readonly IWatchChartsService watchChartsService;
        private readonly ICurrentRequestData currentRequestData;
        
        public WatchChartsController(IWatchChartsService watchChartsService, ICurrentRequestData currentRequestData)
        {
            this.watchChartsService = watchChartsService;
            this.currentRequestData = currentRequestData;
        }

        // Post: api/WatchCharts
        [HttpPost("{editionReferenceId}")]
        public async Task<ActionResult<WatchChartsForReturn>> Add(Guid editionReferenceId, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await watchChartsService.Add(editionReferenceId);
        }

        // GET: api/WatchCharts
        [HttpGet]
        public async Task<ActionResult<SearchResult<WatchChartsForReturn>>> GetAll([FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await watchChartsService.Find<WatchChartsForReturn>();
        }

        // Delete: api/WatchCharts
        [HttpDelete("{editionReferenceId}")]
        public async Task<bool> Delete(Guid editionReferenceId, [FromHeader] string authorization)
        {
            //TODO: validate the user is deleting his own record!!
            currentRequestData.Set(authorization);
            return await watchChartsService.RemoveEdition(editionReferenceId);
        }
    }
}