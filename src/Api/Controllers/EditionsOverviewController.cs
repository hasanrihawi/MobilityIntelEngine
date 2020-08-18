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
    public class EditionsOverviewController : ControllerBase
    {
        private readonly IEditionsOverviewService editionsOverviewService;

        public EditionsOverviewController(IEditionsOverviewService editionsOverviewService)
        {
            this.editionsOverviewService = editionsOverviewService;
        }

        // GET: api/editionsOverview
        [HttpGet]
        public async Task<ActionResult<List<EditionOverviewForReturn>>> Get([FromQuery]string[] ids)
        {
            return await editionsOverviewService.GetByIds(ids);
        }

    }
}
