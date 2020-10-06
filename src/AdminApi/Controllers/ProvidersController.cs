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
    public class ProvidersController : ControllerBase
    {
        private readonly IProvidersService providersService;
        private readonly ICurrentRequestData currentRequestData;

        public ProvidersController(IProvidersService providersService, ICurrentRequestData currentRequestData)
        {
            this.providersService = providersService;
            this.currentRequestData = currentRequestData;
        }

        // Post: api/Providers
        [HttpPost]
        [Authorize(Permissions.GetProvider)]
        public async Task<ActionResult<SearchResult<ProviderForReturn>>> Find(SearchCriteria searchCriteria, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await providersService.Find<ProviderForReturn>(searchCriteria);
        }
    }
}
