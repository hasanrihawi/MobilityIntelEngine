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
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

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
                    request.Headers.Add("User-Agent", "PostmanRuntime/7.26.8");
                    request.Headers.Add("cookie", "tfs_upg=true; dtCookie=v_4_srv_9_sn_L7J2ND566FV60RDLH7GCM4E50R6P30Q6_app-3A1b02c17e3de73d2a_1_ol_0_perc_100000_mul_1; UID=441a2231-1574-45ad-ae79-512ea8c97612; oid=942893937; vt=1323c248-599d-11eb-83dd-12e56de9e2ab; bm_sz=DA92A4B7A0A548AD44A7BA90AB1E63BF~YAAQF986F80i9xR3AQAAn4b9FQoGDcnV87itxRQ9mZPfv8DL23ZGXKpeij5t76sE7JYgaPH8UmUgeM7KPIeY9PFezk5CnneSgwnIYWkuoK2/tkT3pptBqB9FHVq4AX6q9mWxYfEowJVm11ldwEGSEwHZEF9v5v+IHvVGYEqo4I05O1Eoj3yKxmIo7ROiH1p0EA==; intl_splash=false; CTT=0576b480dbba69605e08e4afb551ae28; SID=697a1c53-6b50-47a1-90ef-1b7e25197676; optimizelyEndUserId=oeu1610981675108r0.41099112883203004; rxVisitor=1610981675170K0PTHGSLP55HDHAGHJAJMQ2UT9HL14OK; COM_TEST_FIX=2021-01-18T14%3A54%3A36.256Z; basketTimestamp=1610981676912; _abck=B16C5BD6DCF55133C40F0AD9B3422F4B~0~YAAQF986F98i9xR3AQAAhZz9FQVIIMt2tGd0TcrXc2dMv5AN/oyKTmRQh2zG+3NtM24jnQTKRGOCI7nEnc2N/XcMpHQj+QBM0JafIF5sPJh+YlWxr9RUpP2bULyIzihhwkzVVRMAebkl0SjrX0IiUmYODKHeTKdb3pialK5DnWuCsEZOc8xvwBgwjAIkgt/L4JCkiVlqHD/jX3Jevb8/0ZPjnKnJ2vRnRCygm7P6wCXCLcoUhW1ESvSRb0HfDMkGEAvcFp6m3AMUJyvMcpwKUKfK5vk+nUBCcgUwT8PrnY8v/tWmd7MOa+j+i3gyZLHLBoXTaWobEyLmzAZkfSPgK6l41qb3VG0=~-1~||-1||~-1; AMCVS_F6301253512D2BDB0A490D45%40AdobeOrg=1; s_ecid=MCMID%7C38708123211448568364093748005904330850; _cs_mk=0.2909329799000584_1610981681391; s_cc=true; aam_uuid=43655200926896804223597663850821196096; 52245=; _gcl_au=1.1.1990978294.1610981683; CRTOABE=1; _cs_c=1; locDestZip=04785; locStoreId=463; sc-location-v2=%7B%22meta%22%3A%7B%22CreatedAt%22%3A%222021-01-18T14%3A54%3A44.227Z%22%2C%22ModifiedAt%22%3A%222021-01-18T14%3A54%3A44.866Z%22%2C%22ExpiresAt%22%3A%222022-01-18T14%3A54%3A44.866Z%22%7D%2C%22value%22%3A%22%7B%5C%22physical%5C%22%3A%7B%5C%22zipCode%5C%22%3A%5C%2204785%5C%22%2C%5C%22source%5C%22%3A%5C%22A%5C%22%2C%5C%22captureTime%5C%22%3A%5C%222021-01-18T14%3A54%3A44.226Z%5C%22%7D%2C%5C%22destination%5C%22%3A%7B%5C%22zipCode%5C%22%3A%5C%2204785%5C%22%7D%2C%5C%22store%5C%22%3A%7B%5C%22storeId%5C%22%3A463%2C%5C%22zipCode%5C%22%3A%5C%2204401%5C%22%2C%5C%22storeHydratedCaptureTime%5C%22%3A%5C%222021-01-18T14%3A54%3A44.866Z%5C%22%7D%7D%22%7D; bby_rdp=l; s_sq=%5B%5BB%5D%5D; dtSa=-; ltc=%20; bby_cbc_lb=p-browse-e; bby_prc_lb=p-prc-e; rxvt=1610990682396|1610987854156; dtPC=9$588879685_101h-vKEIDMMAGKTKPMVJDIIHPKHLCLSMIESSR-0e1; AMCV_F6301253512D2BDB0A490D45%40AdobeOrg=1585540135%7CMCMID%7C38708123211448568364093748005904330850%7CMCAAMLH-1611593686%7C6%7CMCAAMB-1611593686%7CRKhpRz8krg2tLO6pguXWp5olkAcUniQYPHaMWWgdJ3xzPWQmdj0y%7CMCOPTOUT-1610996086s%7CNONE%7CMCAID%7CNONE%7CMCCIDH%7C606657531%7CvVersion%7C4.4.0; c2=Computers%20%26%20Tablets%3A%20Monitors%3A%20All%20Monitors%3A%20pdp; _cs_id=bc1afdb4-19ee-af65-b21d-47945f731bd1.1610981683.3.1610988887.1610988887.1602104015.1645145683349.Lax.0; _cs_s=1.1; dtLatC=4");
                    request.Headers.Add("upgrade-insecure-requests", "1");
                    request.Headers.Add("sec-fetch-dest", "document");
                    request.Headers.Add("sec-fetch-mode", "navigate");
                    request.Headers.Add("accept-language", "en-GB,en;q=0.9,en-US;q=0.8,ar;q=0.7,tr;q=0.6");
                    request.Headers.Add("cache-control", "max-age=0");
                    request.Headers.Add("accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9");
                    request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli;
                }
                else if (url.Contains("walmart", StringComparison.InvariantCultureIgnoreCase))
                {
                    request.Headers.Add("cookie", "location-data=94066%3ASan%20Bruno%3ACA%3A%3A0%3A0|21k%3B%3B15.22%2C46y%3B%3B16.96%2C1kf%3B%3B19.87%2C1rc%3B%3B23.22%2C46q%3B%3B25.3%2C2nz%3B%3B25.4%2C2b1%3B%3B27.7%2C4bu%3B%3B28.38%2C2er%3B%3B29.12%2C1o1%3B%3B30.14|2|7|1|1xun%3B16%3B0%3B2.44%2C1xtf%3B16%3B1%3B4.42%2C1xwj%3B16%3B2%3B7.04%2C1ygu%3B16%3B3%3B8.47%2C1xwq%3B16%3B4%3B9.21; DL=94066%2C%2C%2Cip%2C94066%2C%2C; TB_DC_Flap_Test=0; vtc=XqjpYk6Yby1p9dwMMll96M; bstc=XqjpYk6Yby1p9dwMMll96M; mobileweb=0; xpa=4HzD-|JA3ix|U9lfw|ogMwz|s-848; exp-ck=JA3ix1s-8481; TS013ed49a=01538efd7c8b4429546234fb831a634e823a02e53810df67943aaa1882a91359fad0e7479534e320789fa7de4ab321ea17e4d09a5a; athrvi=RVI~h34f60ee1; xpm=1%2B1611935082%2BXqjpYk6Yby1p9dwMMll96M~%2B0; TBV=7; _pxvid=e89fb4ba-6248-11eb-99b9-0242ac12000e; cart-item-count=0; _gcl_au=1.1.896141079.1611935085; _fbp=fb.1.1611935085565.710775098; viq=Walmart; tb_sw_supported=true; TB_SFOU-75=0; _px3=2080304d98b2913e7d0f7e9c7e5fc3737efd8e372bacb2efcde47c772d444e64:asGPnGOacs94KTj9TOAH1mf4E+wLWnpC04pCxxY8nmDZnLrn+dChmsBwn5FELFen03ucyVZs55WTnG85OIe7qw==:1000:F5TI6mZVUMAAki/HBgiwcX3xiL4d4zhEa22U5QEPjDsZBt/81CqDEXQ8MCvFpJzw+ybn/Wt5c6hZ/btcw4zLCJhY24AnzhftuEAfYb6TcaWUZPJIVkYm3pBhqk73vX523f5k0yGP7vdVWYQ3LYy6kxV8RyAgkcOAbkioEnFq/wk=; next-day=1612036800|true|false|1612180800|1611937197; TS01b0be75=01538efd7cf870c1f25b60d045a0b11829029b78e4a136b05873d0247af2820cb567d5f311c39eff7ec8b31a886ee6165c7e677fcb; ndcache=d; _pxff_tm=1; s_sess_2=c32_v%3DS2H%2Cnull%3B%20prop32%3DS2H-V%2CS2H; _uetsid=e93057b0624811eb8d462d6eea5cba01; _uetvid=e93060f0624811ebb7e20fd9d0510b9e; _pxde=89c1f558609237d976d7bba3c64a9da76ebf023d6d41e7fc04bb4b6207bb092f:eyJ0aW1lc3RhbXAiOjE2MTE5MzczNzY0NzIsImZfa2IiOjAsImlwY19pZCI6W119; adblocked=false; akavpau_p8=1611937982~id=8679977f6e075dfc4d53e0e2e11728a4; com.wm.reflector=\"reflectorid: 0000000000000000000000@lastupd: 1611937382649@firstcreate: 1611935082592");
                    request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/85.0.4183.121 Safari/537.36");
                    request.Headers.Add("accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9");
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

        [HttpPut("WebDriver")]
        public async Task<ActionResult> WebDriver(string url)
        {
            var path = System.IO.Path.GetDirectoryName(this.GetType().Assembly.Location);
            var fileEx = System.IO.File.Exists(Path.Combine(path, "chromedriver"));
            try
            {
                var options = new ChromeOptions();
                //options.BinaryLocation = Path.Combine(path, "chromedriver");
                //options.AddArgument("--start-maximized");
                //options.AddArgument("--no-sandbox");
                //options.AddArgument("--headless");
                //options.AddArgument("--disable-dev-shm-usage");
                //options.AddExcludedArguments("excludeSwitches", "enable-automation");
                

                using IWebDriver driver = new ChromeDriver(path, options);
                driver.Url = url;
                //driver.Navigate();
                var html = driver.PageSource;
                //driver.Close();

                return new FileContentResult(Encoding.UTF8.GetBytes(html), "APPLICATION/octet-stream")
                {
                    FileDownloadName = $"content-{DateTime.Now.Ticks}.html"
                };


            }
            catch (Exception ex)
            {
                return BadRequest($"fileEx {fileEx} {path} {ex.Message}");
            }
        }

        [HttpPost("EditionSearch")]
        public async Task<ActionResult<EditionSearchForReturn>> Search(string name)
        {
            return await pricingService.Search(new EditionSearchCriteria { ProvidedName = name });
        }
    }
}