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
    [Authorize(ConfigurationConsts.AuthorizationPolicy)]
    public class EditionsHourlyController : ControllerBase
    {
        private readonly IEditionHourlyService editionHourlyService;

        public EditionsHourlyController(IEditionHourlyService editionHourlyService)
        {
            this.editionHourlyService = editionHourlyService;
        }

        // GET: api/editionHourly
        [HttpGet]
        public async Task<ActionResult<List<EditionHourlyForReturn>>> GetByEditionReferenceIds([FromQuery]Guid[] editionReferenceIds, HourlyTimeFrameEnum timeFrameCriteria)
        {
            return await editionHourlyService.GetByIds(editionReferenceIds, timeFrameCriteria);
        }

    }
}