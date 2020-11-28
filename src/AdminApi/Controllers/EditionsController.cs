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
    public class EditionsController : ControllerBase
    {
        private readonly IEditionsService editionsService;
        private readonly ICurrentRequestData currentRequestData;

        public EditionsController(IEditionsService editionsService, ICurrentRequestData currentRequestData)
        {
            this.editionsService = editionsService;
            this.currentRequestData = currentRequestData;
        }

        // GET: api/Editions
        [HttpPost]
        [Authorize(Permissions.GetEdition)]
        public async Task<ActionResult<SearchResult<EditionForReturn>>> Find(SearchCriteria searchCriteria, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await editionsService.Find<EditionForReturn>(searchCriteria);
        }

        // GET api/Editions/5
        [HttpGet("{referenceId}")]
        [Authorize(Permissions.GetEdition)]
        public async Task<ActionResult<EditionForReturn>> GetByReferenceId(Guid referenceId, [FromHeader] string authorization)
        {
            return await editionsService.GetByReferenceId<EditionForReturn>(referenceId);
        }


    }
}
