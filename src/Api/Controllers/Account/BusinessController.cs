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
        private readonly IBusinessService businessService;
        private readonly ICurrentRequestData currentRequestData;

        public BusinessController(IBusinessService businessService, ICurrentRequestData currentRequestData)
        {
            this.businessService = businessService;
            this.currentRequestData = currentRequestData;
        }

        // Post: api/Business
        [HttpPost]
        public async Task<ActionResult<BusinessForReturn>> Add(BusinessForAdd BusinessForAdd, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await businessService.Add(BusinessForAdd);
        }

        // GET: api/Business
        [HttpGet]
        public async Task<ActionResult<BusinessForReturn>> GetBusinessStatus([FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await businessService.Get();
        }

        [HttpGet("name/{name}")]
        public async Task<ActionResult<BusinessForReturn>> GetByName(string name, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await businessService.GetByName(name);
        }


    }
}
