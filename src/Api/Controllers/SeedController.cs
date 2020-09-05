using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(ConfigurationConsts.AuthorizationPolicy)]
    public class SeedController : ControllerBase
    {
        private readonly ISeedService seedService;
        private readonly ICurrentRequestData currentRequestData;

        public SeedController(ISeedService seedService, ICurrentRequestData currentRequestData)
        {
            this.seedService = seedService;
            this.currentRequestData = currentRequestData;
        }

        // Post: api/seed
        [HttpPost]
        public async Task<ActionResult<string>> Execute(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return Content("file not selected");

                var result = new StringBuilder();
                using (var reader = new StreamReader(file.OpenReadStream()))
                {
                    while (reader.Peek() >= 0)
                        result.AppendLine(reader.ReadLine());
                }
                //if (string.IsNullOrWhiteSpace(commandForExecute.Code) || commandForExecute.Code != "nTSuKsKuj45n8jGHBeMUMn8v")
                //    return BadRequest();
                //currentRequestData.Set(authorization);
                var res = await seedService.ExecuteSqlCommandAsync(new CommandForExecute() { CommandText = result.ToString() });
                return res.ToString();
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
    }
}