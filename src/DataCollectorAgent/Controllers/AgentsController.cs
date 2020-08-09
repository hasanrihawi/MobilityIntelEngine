using System;
using System.Linq;
using System.Threading.Tasks;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core.AppSettings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgentsController : ControllerBase
    {
        private readonly ILinksService linksService;
        private readonly AppSettings appSettings;

        public AgentsController(ILinksService linksService, IOptions<AppSettings> options)
        {
            this.linksService = linksService;
            this.appSettings = options.Value;
        }

        [HttpPost]
        public async Task Run()
        {
            var result = await linksService.GetActiveLinks<LinkForAgent>(appSettings);

            var item = result.Result.FirstOrDefault();

            item.NextTime = DateTime.UtcNow.AddDays(-1).AddMinutes(appSettings.DataCollectorAgentSettings.TimeOutByMinutes);

            var agent1 = await linksService.BookingLink<LinkForAgent>(item);

            var agent2 = await linksService.BookingLink<LinkForAgent>(item);
        }
    }
}
