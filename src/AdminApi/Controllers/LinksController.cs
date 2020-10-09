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
        private readonly ILinksService linksService;
        private readonly ICurrentRequestData currentRequestData;
        
        public LinksController(ILinksService linksService, ICurrentRequestData currentRequestData)
        {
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
        public async Task<ActionResult<List<LinkForReturn>>> Add(LinkForAdd linkForAdd, [FromHeader] string authorization)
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
            await linksService.Delete(referenceId);
        }
    }
}
