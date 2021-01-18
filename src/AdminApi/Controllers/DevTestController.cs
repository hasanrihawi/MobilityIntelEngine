using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using com.API.Models;
using com.API.Models.ReturnModel;
using com.API.Models.SearchModel;
using com.Service.Interfaces;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AdminApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DevTestController : ControllerBase
    {
        private readonly IEditionSearchEngineService pricingService;

        public DevTestController(IEditionSearchEngineService pricingService)
        {
            this.pricingService = pricingService;
        }

        [HttpPut("content/{url}")]
        public async Task<ActionResult> DownloadHtmlContent(string url)
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Uri.UnescapeDataString(url));
                if (url.Contains("Bestbuy", StringComparison.InvariantCultureIgnoreCase))
                {
                    request.Headers.Add("User-Agent", "PostmanRuntime/7.26.8");
                    request.Headers.Add("accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9");
                    request.AutomaticDecompression = request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli;
                }
                else
                {
                    request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/85.0.4183.121 Safari/537.36");
                    request.Headers.Add("accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9");
                    request.AutomaticDecompression = request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli;
                }

                using HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync();

                using Stream receiveStream = response.GetResponseStream();

                using var memoryStream = new MemoryStream();

                receiveStream.CopyTo(memoryStream);
                var array = memoryStream.ToArray();


                return new FileContentResult(array, "APPLICATION/octet-stream")
                {
                    FileDownloadName = $"content-{DateTime.Now.Ticks}.html"
                };
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("EditionSearch")]
        public async Task<ActionResult<EditionSearchForReturn>> Search(string name)
        {
            return await pricingService.Search(new EditionSearchCriteria { ProvidedName = name });
        }
    }
}