using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using com.API.Models;
using com.API.Models.SearchModel;
using com.Service.Interfaces;
using com.Shared.Core.Consts;
using LumenWorks.Framework.IO.Csv;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(ConfigurationConsts.AuthorizationPolicy)]
    public class PricingController : ControllerBase
    {
        private readonly IPricingService pricingService;

        public PricingController(IPricingService pricingService)
        {
            this.pricingService = pricingService;
        }

        // GET: api/PricingInfos
        [HttpPost]
        public async Task<ActionResult<EditionSearchForReturn[]>> Get(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return Content("file not selected");

            //var productsCriterias = new List<EditionSearchCriteria>();

            //using (var reader = new StreamReader(file.OpenReadStream()))
            //{
            //    //while (reader.Peek() >= 0)
            //    //{
            //    //    var line = reader.ReadLine();
            //    //    var values = line.Split(';');

            //    //}

            //    var csv = new CachedCsvReader(reader, true);
            //    csv.ReadToEnd();

            //}

            

            return await pricingService.GetEditionPricies(file);

        }

    }
}