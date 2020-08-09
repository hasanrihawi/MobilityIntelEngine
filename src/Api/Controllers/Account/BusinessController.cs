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
    public class BusinessController : ControllerBase
    {
        private readonly IBusinessService accountsService;
        private readonly ICurrentRequestData currentRequestData;

        public BusinessController(IBusinessService accountsService, ICurrentRequestData currentRequestData)
        {
            this.accountsService = accountsService;
            this.currentRequestData = currentRequestData;
        }

        // GET: api/Business
        [HttpPost]
        public async Task<ActionResult<BusinessForReturn>> Add(BusinessForAdd BusinessForAdd, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await accountsService.Add(BusinessForAdd);
        }

        // GET: api/Business
        [HttpGet]
        public async Task<ActionResult<BusinessForReturn>> GetBusinessStatus([FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await accountsService.Get();
        }


    }
}
