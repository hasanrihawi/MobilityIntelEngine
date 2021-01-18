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

        [HttpPut("content")]
        public async Task<ActionResult> DownloadHtmlContent(string url)
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Uri.UnescapeDataString(url));
                if (url.Contains("Bestbuy", StringComparison.InvariantCultureIgnoreCase))
                {
                    request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/87.0.4280.141 Safari/537.36");
                    request.Headers.Add("cookie", "tfs_upg=true; dtCookie=v_4_srv_9_sn_L7J2ND566FV60RDLH7GCM4E50R6P30Q6_app-3A1b02c17e3de73d2a_1_ol_0_perc_100000_mul_1; UID=441a2231-1574-45ad-ae79-512ea8c97612; oid=942893937; vt=1323c248-599d-11eb-83dd-12e56de9e2ab; bm_sz=DA92A4B7A0A548AD44A7BA90AB1E63BF~YAAQF986F80i9xR3AQAAn4b9FQoGDcnV87itxRQ9mZPfv8DL23ZGXKpeij5t76sE7JYgaPH8UmUgeM7KPIeY9PFezk5CnneSgwnIYWkuoK2/tkT3pptBqB9FHVq4AX6q9mWxYfEowJVm11ldwEGSEwHZEF9v5v+IHvVGYEqo4I05O1Eoj3yKxmIo7ROiH1p0EA==; intl_splash=false; CTT=0576b480dbba69605e08e4afb551ae28; SID=697a1c53-6b50-47a1-90ef-1b7e25197676; optimizelyEndUserId=oeu1610981675108r0.41099112883203004; rxVisitor=1610981675170K0PTHGSLP55HDHAGHJAJMQ2UT9HL14OK; COM_TEST_FIX=2021-01-18T14%3A54%3A36.256Z; basketTimestamp=1610981676912; _abck=B16C5BD6DCF55133C40F0AD9B3422F4B~0~YAAQF986F98i9xR3AQAAhZz9FQVIIMt2tGd0TcrXc2dMv5AN/oyKTmRQh2zG+3NtM24jnQTKRGOCI7nEnc2N/XcMpHQj+QBM0JafIF5sPJh+YlWxr9RUpP2bULyIzihhwkzVVRMAebkl0SjrX0IiUmYODKHeTKdb3pialK5DnWuCsEZOc8xvwBgwjAIkgt/L4JCkiVlqHD/jX3Jevb8/0ZPjnKnJ2vRnRCygm7P6wCXCLcoUhW1ESvSRb0HfDMkGEAvcFp6m3AMUJyvMcpwKUKfK5vk+nUBCcgUwT8PrnY8v/tWmd7MOa+j+i3gyZLHLBoXTaWobEyLmzAZkfSPgK6l41qb3VG0=~-1~||-1||~-1; AMCVS_F6301253512D2BDB0A490D45%40AdobeOrg=1; s_ecid=MCMID%7C38708123211448568364093748005904330850; _cs_mk=0.2909329799000584_1610981681391; s_cc=true; aam_uuid=43655200926896804223597663850821196096; 52245=; _gcl_au=1.1.1990978294.1610981683; CRTOABE=1; _cs_c=1; locDestZip=04785; locStoreId=463; sc-location-v2=%7B%22meta%22%3A%7B%22CreatedAt%22%3A%222021-01-18T14%3A54%3A44.227Z%22%2C%22ModifiedAt%22%3A%222021-01-18T14%3A54%3A44.866Z%22%2C%22ExpiresAt%22%3A%222022-01-18T14%3A54%3A44.866Z%22%7D%2C%22value%22%3A%22%7B%5C%22physical%5C%22%3A%7B%5C%22zipCode%5C%22%3A%5C%2204785%5C%22%2C%5C%22source%5C%22%3A%5C%22A%5C%22%2C%5C%22captureTime%5C%22%3A%5C%222021-01-18T14%3A54%3A44.226Z%5C%22%7D%2C%5C%22destination%5C%22%3A%7B%5C%22zipCode%5C%22%3A%5C%2204785%5C%22%7D%2C%5C%22store%5C%22%3A%7B%5C%22storeId%5C%22%3A463%2C%5C%22zipCode%5C%22%3A%5C%2204401%5C%22%2C%5C%22storeHydratedCaptureTime%5C%22%3A%5C%222021-01-18T14%3A54%3A44.866Z%5C%22%7D%7D%22%7D; bby_rdp=l; s_sq=%5B%5BB%5D%5D; dtSa=-; ltc=%20; bby_cbc_lb=p-browse-e; bby_prc_lb=p-prc-e; rxvt=1610990682396|1610987854156; dtPC=9$588879685_101h-vKEIDMMAGKTKPMVJDIIHPKHLCLSMIESSR-0e1; AMCV_F6301253512D2BDB0A490D45%40AdobeOrg=1585540135%7CMCMID%7C38708123211448568364093748005904330850%7CMCAAMLH-1611593686%7C6%7CMCAAMB-1611593686%7CRKhpRz8krg2tLO6pguXWp5olkAcUniQYPHaMWWgdJ3xzPWQmdj0y%7CMCOPTOUT-1610996086s%7CNONE%7CMCAID%7CNONE%7CMCCIDH%7C606657531%7CvVersion%7C4.4.0; c2=Computers%20%26%20Tablets%3A%20Monitors%3A%20All%20Monitors%3A%20pdp; _cs_id=bc1afdb4-19ee-af65-b21d-47945f731bd1.1610981683.3.1610988887.1610988887.1602104015.1645145683349.Lax.0; _cs_s=1.1; dtLatC=4");
                    request.Headers.Add("upgrade-insecure-requests", "1");
                    request.Headers.Add("sec-fetch-dest", "document");
                    request.Headers.Add("sec-fetch-mode", "navigate");
                    request.Headers.Add("accept-language", "en-GB,en;q=0.9,en-US;q=0.8,ar;q=0.7,tr;q=0.6");
                    request.Headers.Add("cache-control", "max-age=0");
                    request.Headers.Add("accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9");
                    request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli;
                }
                else
                {
                    request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/85.0.4183.121 Safari/537.36");
                    request.Headers.Add("accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9");
                    request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli;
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