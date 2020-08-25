using System;
using System.Collections.Generic;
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
    //[Authorize(ConfigurationConsts.AuthorizationPolicy)]
    public class EditionsDailyController : ControllerBase
    {
        private readonly IEditionDailyService editionsOverviewService;

        public EditionsDailyController(IEditionDailyService editionsOverviewService)
        {
            this.editionsOverviewService = editionsOverviewService;
        }

        // GET: api/editionDaily
        [HttpGet]
        public async Task<ActionResult<List<EditionDailyForReturn>>> GetByEditionReferenceIds([FromQuery]Guid[] editionReferenceIds, DailyTimeFrameEnum timeFrameCriteria)
        {
            return await editionsOverviewService.GetByIds(editionReferenceIds, timeFrameCriteria);
        }

    }
}