using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostReportsController : ControllerBase
    {
        private readonly IPostReportService postReportService;
        private readonly ICurrentRequestData currentRequestData;

        public PostReportsController(IPostReportService postReportService, ICurrentRequestData currentRequestData)
        {
            this.postReportService = postReportService;
            this.currentRequestData = currentRequestData;
        }

        [HttpPost]
        public async Task Add(PostReportForAdd model, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            await postReportService.Add(model);
        }

    }
}
