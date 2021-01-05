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
        [Authorize(Permissions.GetBrand)]
        public async Task<ActionResult<SearchResult<AttributeNamesForReturn>>> Get()
        {
            return await attributeNamesService.Find<AttributeNamesForReturn>();
        }

        [HttpGet("{referenceId}/Values")]
        [Authorize(Permissions.GetBrand)]
        public async Task<ActionResult<SearchResult<AttributeValuesForReturn>>> GetByReferenceId(Guid referenceId)
        {
            SearchCriteria search = new SearchCriteria();
            search.AttributeNameReferenceId = referenceId;
            return await attributeValuesService.Find<AttributeValuesForReturn>(search);
        }

        //[HttpPost]
        //[Authorize(Permissions.WriteBrand)]
        //public async Task<ActionResult<BrandForReturn>> Update(BrandForReturn brandForReturn)
        //{
        //    return await brandsService.Update<BrandForReturn>(brandForReturn);
        //}

        //[HttpPut]
        //[Authorize(Permissions.WriteBrand)]
        //public async Task<ActionResult<BrandForReturn>> Add(BrandForAdd brandForAdd)
        //{
        //    return await brandsService.Add<BrandForReturn, BrandForAdd>(brandForAdd);
        //}

        //[HttpDelete("{referenceId}")]
        //[Authorize(Permissions.DeleteBrand)]
        //public async Task Delete(Guid referenceId)
        //{
        //    await brandsService.Delete(referenceId);
        //}

    }
}