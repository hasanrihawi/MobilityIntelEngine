using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttributesController : ControllerBase
    {
        private readonly IAttributeNamesService attributeNamesService;
        private readonly IAttributeValuesService attributeValuesService;

        public AttributesController(IAttributeNamesService attributeNamesService, IAttributeValuesService attributeValuesService)
        {
            this.attributeNamesService = attributeNamesService;
            this.attributeValuesService = attributeValuesService;
        }

        [HttpGet]
        [Authorize(Permissions.GetAttribute)]
        public async Task<ActionResult<SearchResult<AttributeNamesForReturn>>> Get()
        {
            return await attributeNamesService.Find<AttributeNamesForReturn>();
        }

        // GET api/Attributes/5/AttributeName
        [HttpGet("{referenceId}/AttributeName")]
        [Authorize(Permissions.GetAttribute)]
        public async Task<ActionResult<AttributeNamesForReturn>> GetAttributeNameByReferenceId(Guid referenceId)
        {
            var result = await attributeNamesService.GetByReferenceId<AttributeNamesForReturn>(referenceId);
            if (result == null)
                return NotFound();
            return result;
        }

        [HttpGet("{referenceId}/Values")]
        [Authorize(Permissions.GetAttribute)]
        public async Task<ActionResult<SearchResult<AttributeValuesForReturn>>> GetByReferenceId(Guid referenceId)
        {
            return await attributeValuesService.Find<AttributeValuesForReturn>(new SearchCriteria() { AttributeNameReferenceId = referenceId });
        }

        [HttpPost("{referenceId}/Values")]
        [Authorize(Permissions.WriteAttribute)]
        public async Task<ActionResult<AttributeValuesForReturn>> Add(Guid referenceId, AttributeValueForAdd attributeValueForAdd)
        {
            return await attributeValuesService.AddValue(referenceId, attributeValueForAdd);
        }

        [HttpPut("Values/{referenceId}/Rename")]
        [Authorize(Permissions.WriteAttribute)]
        public async Task<ActionResult<AttributeValuesForReturn>> Rename(Guid referenceId, AttributeValueForRename  attributeValueForRename)
        {
            return await attributeValuesService.Rename(referenceId, attributeValueForRename);
        }

        [HttpPut("Values/Sort")]
        [Authorize(Permissions.WriteAttribute)]
        public async Task Sort(AttributeValueForResort[] attributeValueForResort)
        {
            await attributeValuesService.Resort(attributeValueForResort);
        }

        [HttpDelete("Values/{referenceId}")]
        [Authorize(Permissions.DeleteAttribute)]
        public async Task Delete(Guid referenceId)
        {
            await attributeValuesService.DeleteValue(referenceId);
        }

    }
}