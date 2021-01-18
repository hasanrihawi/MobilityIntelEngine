using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using com.API.Models;
using com.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PricingController : ControllerBase
    {
        private readonly IPricingService pricingService;

        public PricingController(IPricingService pricingService)
        {
            this.pricingService = pricingService;
        }

        // GET: api/PricingInfos
        [HttpGet]
        public async Task<ActionResult<EditionSearchForReturn[]>> Get(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return Content("file not selected");

            var result = new StringBuilder();
            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                while (reader.Peek() >= 0)
                    result.AppendLine(reader.ReadLine());
            }

            List<string> productNames = null;

            return await pricingService.GetEditionPricies(productNames);
        }

    }
}