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
    public class WatchListController : ControllerBase
    {
        private readonly IWatchListService watchListService;
        private readonly ICurrentRequestData currentRequestData;

        public WatchListController(IWatchListService watchListService, ICurrentRequestData currentRequestData)
        {
            this.watchListService = watchListService;
            this.currentRequestData = currentRequestData;
        }

        // Post: api/WatchList
        [HttpPost("{editionReferenceId}")]
        public async Task<ActionResult<WatchListForReturn>> Add(Guid editionReferenceId, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await watchListService.Add(editionReferenceId);
        }

        // GET: api/WatchList
        [HttpGet]
        public async Task<ActionResult<SearchResult<WatchListForReturn>>> GetAll([FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await watchListService.Find<WatchListForReturn>();
        }

        // Delete: api/WatchList
        [HttpDelete("{editionReferenceId}")]
        public async Task<bool> Delete(Guid editionReferenceId, [FromHeader] string authorization)
        {
            //TODO: validate the user is deleting his own record!!
            currentRequestData.Set(authorization);
            return await watchListService.RemoveEdition(editionReferenceId);
        }
    }
}