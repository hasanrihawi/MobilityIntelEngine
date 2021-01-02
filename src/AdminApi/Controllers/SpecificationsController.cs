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
    //[Authorize(ConfigurationConsts.AuthorizationPolicy)]
    public class SpecificationsController : ControllerBase
    {
        private readonly ISpecificationsService specificationsService;
        private readonly ICurrentRequestData currentRequestData;

        public SpecificationsController(ISpecificationsService specificationsService, ICurrentRequestData currentRequestData)
        {
            this.specificationsService = specificationsService;
            this.currentRequestData = currentRequestData;
        }

        // Post: api/Specifications
        [HttpPost]
        [Authorize(Permissions.GetSpecification)]
        public async Task<ActionResult<SearchResult<SpecificationForReturn>>> Find(SearchCriteria searchCriteria, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await specificationsService.Find<SpecificationForReturn>(searchCriteria);
        }

        // Post: api/Specifications/SpecsWhichMissingLinks
        [HttpPost("SpecsWhichMissingLinks")]
        [Authorize(Permissions.GetSpecification)]
        public async Task<ActionResult<SearchResult<SpecificationForReturn>>> FindSpecsWhichMissingLinks(SearchCriteria searchCriteria, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await specificationsService.FindSpecsWhichMissingLinks(searchCriteria);
        }

        // GET api/Specifications/5
        [HttpGet("{referenceId}")]
        [Authorize(Permissions.GetSpecification)]
        public async Task<ActionResult<SpecificationForReturn>> GetByReferenceId(Guid referenceId)
        {
            var result = await specificationsService.GetByReferenceId<SpecificationForReturn>(referenceId);
            if (result == null)
                return NotFound();
            return result;
        }

        // Put api/Specifications
        [HttpPut]
        [Authorize(Permissions.GetSpecification)]
        public async Task<ActionResult<SpecificationForReturn>> Add(SpecificationForAdd SpecificationForAdd)
        {
            return await specificationsService.Add(SpecificationForAdd);
        }

        // Delete api/Specifications/5
        [HttpDelete("{referenceId}")]
        [Authorize(Permissions.GetSpecification)]
        public async Task Delete(Guid referenceId)
        {
            await specificationsService.MarkAsDeletedAllSpecificationTreeAsync(referenceId);
        }

    }
}
