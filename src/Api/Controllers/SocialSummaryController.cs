using com.API.Models;

using com.Service.Interfaces;
using com.Shared.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SocialSummaryController : ControllerBase
    {
        private readonly ISocialSummaryService socialSummaryService;
        private readonly ICurrentRequestData currentRequestData;

        public SocialSummaryController(ISocialSummaryService socialSummaryService, ICurrentRequestData currentRequestData)
        {
            this.socialSummaryService = socialSummaryService;
            this.currentRequestData = currentRequestData;
        }


        [HttpGet]
        public async Task<ActionResult<SocialSummaryForReturn>> Get([FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await socialSummaryService.GetSocialSummary();
        }

        [HttpGet("user/{referenceId}")]
        public async Task<ActionResult<SocialSummaryForReturn>> Get(Guid referenceId, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await socialSummaryService.GetSocialSummary(referenceId);
        }
    }
}
