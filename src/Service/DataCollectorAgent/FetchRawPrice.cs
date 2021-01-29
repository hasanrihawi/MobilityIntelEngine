using com.API.Models;
using com.Shared.Core;
using Microsoft.Extensions.Logging;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace com.Service.DataCollectorAgent
{
    internal class FetchRawPrice
    {
        public static async Task<FetchPriceResult> Process(LinkForAgent link)
        {
            try
            {
                normalizeUrl(link);
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(link.URL);
                SetHeaders(link, request);
                request.Timeout = 50000;
                using HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync();
                if (response.StatusCode == HttpStatusCode.NotFound)
                    return pageNotFound(response.StatusCode);

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    using Stream receiveStream = response.GetResponseStream();
                    StreamReader readStream = null;

                    if (string.IsNullOrWhiteSpace(response.CharacterSet))
                        readStream = new StreamReader(receiveStream);
                    else
                        readStream = new StreamReader(receiveStream, Encoding.GetEncoding(response.CharacterSet));

                    string contentPage = readStream.ReadToEnd();

                    readStream.Close();


                    foreach (var template in link.ProviderTemplates.OrderBy(c => c.Sort))
                    {
                        var findStrtIndex = contentPage.IndexOf(template.StartText);
                        var strtIndex = findStrtIndex + template.StartText.Length;
                        var endIndex = contentPage.IndexOf(template.EndText, strtIndex);

                        if (findStrtIndex <= 0 || endIndex <= 0)
                        {
                            if (isBlocked(contentPage))
                                return blockedError(response.StatusCode);
                            else
                                continue;
                        }


                        var pricePlace = contentPage.Substring(strtIndex, endIndex - strtIndex);
                        var match = Regex.Match(pricePlace, template.PriceExpressions);

                        if (match.Success)
                        {

                            if (pricePlace.Length > 4000)
                                return priceNotFound(response.StatusCode);

                            if (!pricePlace.Contains("$"))
                                return priceNotMatchRuleError("USD price not found");

                            FetchPriceResult finalResult = new FetchPriceResult();
                            finalResult.Price = Convert.ToDouble(match.Value);
                            finalResult.Status = LinkActivityStatus.Success;
                            finalResult.ResponseStatusCode = response.StatusCode;
                            return finalResult;
                        }
                    }

                    if (isBlocked(contentPage))
                        return blockedError(response.StatusCode);
                }

                return priceNotFound(response.StatusCode);
            }
            catch (System.Net.WebException ex)
            {
                var response = ex.Response as HttpWebResponse;

                if (response != null)
                {
                    if (response.StatusCode == HttpStatusCode.BadRequest && link.ProviderName.Equals("ebay", StringComparison.InvariantCultureIgnoreCase))
                        return blockedError(response.StatusCode);
                    else if (response.StatusCode == HttpStatusCode.NotFound || response.StatusCode == HttpStatusCode.BadRequest || response.StatusCode == HttpStatusCode.Gone)
                        return pageNotFound(response.StatusCode);

                    else if (response != null && response.StatusCode == HttpStatusCode.ServiceUnavailable)
                        return unavailableError(response.StatusCode);
                }

                typeof(FetchRawPrice).Log().LogError(ex, $"LinkId: {link.Id} {ex.Message}");
                return unexpectedError();

            }
            catch (Exception ex)
            {
                typeof(FetchRawPrice).Log().LogError(ex, $"LinkId: {link.Id} {ex.Message}");
                return unexpectedError();
            }
        }

        private static void SetHeaders(LinkForAgent link, HttpWebRequest request)
        {
            if (link.ProviderName.Equals("ebay", StringComparison.InvariantCultureIgnoreCase))
            {
                request.Headers.Add("accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9");
                request.Headers.Add("accept-language", "en-GB,en;q=0.9,en-US;q=0.8,ar;q=0.7,tr;q=0.6");
                request.Headers.Add("cache-control", "max-age=0");
                request.Headers.Add("sec-fetch-dest", "document");
                request.Headers.Add("sec-fetch-mode", "navigate");
                request.Headers.Add("sec-fetch-site", "none");
                request.Headers.Add("sec-fetch-user", "?1");
                request.Headers.Add("upgrade-insecure-requests", "1");
                request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/87.0.4280.141 Safari/537.36");
                request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli;
            }
            else if (link.ProviderName.Equals("Bestbuy"))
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
            if (link.ProviderName.Equals("Walmart"))
            {
                request.Headers.Add("cookie", "location-data=94066%3ASan%20Bruno%3ACA%3A%3A0%3A0|21k%3B%3B15.22%2C46y%3B%3B16.96%2C1kf%3B%3B19.87%2C1rc%3B%3B23.22%2C46q%3B%3B25.3%2C2nz%3B%3B25.4%2C2b1%3B%3B27.7%2C4bu%3B%3B28.38%2C2er%3B%3B29.12%2C1o1%3B%3B30.14|2|7|1|1xun%3B16%3B0%3B2.44%2C1xtf%3B16%3B1%3B4.42%2C1xwj%3B16%3B2%3B7.04%2C1ygu%3B16%3B3%3B8.47%2C1xwq%3B16%3B4%3B9.21; DL=94066%2C%2C%2Cip%2C94066%2C%2C; TB_DC_Flap_Test=0; vtc=XqjpYk6Yby1p9dwMMll96M; bstc=XqjpYk6Yby1p9dwMMll96M; mobileweb=0; xpa=4HzD-|JA3ix|U9lfw|ogMwz|s-848; exp-ck=JA3ix1s-8481; TS013ed49a=01538efd7c8b4429546234fb831a634e823a02e53810df67943aaa1882a91359fad0e7479534e320789fa7de4ab321ea17e4d09a5a; athrvi=RVI~h34f60ee1; xpm=1%2B1611935082%2BXqjpYk6Yby1p9dwMMll96M~%2B0; TBV=7; _pxvid=e89fb4ba-6248-11eb-99b9-0242ac12000e; cart-item-count=0; _gcl_au=1.1.896141079.1611935085; _fbp=fb.1.1611935085565.710775098; viq=Walmart; tb_sw_supported=true; TB_SFOU-75=0; _px3=2080304d98b2913e7d0f7e9c7e5fc3737efd8e372bacb2efcde47c772d444e64:asGPnGOacs94KTj9TOAH1mf4E+wLWnpC04pCxxY8nmDZnLrn+dChmsBwn5FELFen03ucyVZs55WTnG85OIe7qw==:1000:F5TI6mZVUMAAki/HBgiwcX3xiL4d4zhEa22U5QEPjDsZBt/81CqDEXQ8MCvFpJzw+ybn/Wt5c6hZ/btcw4zLCJhY24AnzhftuEAfYb6TcaWUZPJIVkYm3pBhqk73vX523f5k0yGP7vdVWYQ3LYy6kxV8RyAgkcOAbkioEnFq/wk=; next-day=1612036800|true|false|1612180800|1611937197; TS01b0be75=01538efd7cf870c1f25b60d045a0b11829029b78e4a136b05873d0247af2820cb567d5f311c39eff7ec8b31a886ee6165c7e677fcb; ndcache=d; _pxff_tm=1; s_sess_2=c32_v%3DS2H%2Cnull%3B%20prop32%3DS2H-V%2CS2H; _uetsid=e93057b0624811eb8d462d6eea5cba01; _uetvid=e93060f0624811ebb7e20fd9d0510b9e; _pxde=89c1f558609237d976d7bba3c64a9da76ebf023d6d41e7fc04bb4b6207bb092f:eyJ0aW1lc3RhbXAiOjE2MTE5MzczNzY0NzIsImZfa2IiOjAsImlwY19pZCI6W119; adblocked=false; akavpau_p8=1611937982~id=8679977f6e075dfc4d53e0e2e11728a4; com.wm.reflector=\"reflectorid: 0000000000000000000000@lastupd: 1611937382649@firstcreate: 1611935082592");
                request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/85.0.4183.121 Safari/537.36");
                request.Headers.Add("accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9");
                request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
            }
            else
            {
                request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/85.0.4183.121 Safari/537.36");
                request.Headers.Add("accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9");
                request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
            }

        }

        private static void normalizeUrl(LinkForAgent link)
        {
            if (link.ProviderName.Equals("Bestbuy"))
                link.URL += "&intl=nosplash";
        }

        #region private Methods
        private static bool isBlocked(string contentPage)
        {
            var result = false;

            ///Amazon Block Screen
            result |= (contentPage.Contains("Enter the characters you see below", StringComparison.InvariantCultureIgnoreCase) &&
                contentPage.Contains("Type the characters you see in this image", StringComparison.InvariantCultureIgnoreCase));

            ///Newegg Block Screen
            result |= (contentPage.Contains("Are you a human?", StringComparison.InvariantCultureIgnoreCase) &&
                       contentPage.Contains("To help us better protect your account security, please check the CAPTCHA box below.", StringComparison.InvariantCultureIgnoreCase));

            ///Walmart Block Screen
            result |= (contentPage.Contains("Verify your identity", StringComparison.InvariantCultureIgnoreCase) &&
                       contentPage.Contains("Help us keep your account safe by clicking on the checkbox below", StringComparison.InvariantCultureIgnoreCase));

            return result;
        }

        private static FetchPriceResult pageNotFound(HttpStatusCode httpStatus)
        {
            return new FetchPriceResult() { Status = LinkActivityStatus.Failed_PageNotFound, ResponseStatusCode = httpStatus, Description = "Please make sure the page not expired" };
        }

        private static FetchPriceResult unexpectedError()
        {
            return new FetchPriceResult() { Status = LinkActivityStatus.Failed_UnexpectedError };
        }

        private static FetchPriceResult priceNotMatchRuleError(string description)
        {
            return new FetchPriceResult() { Status = LinkActivityStatus.Failed_PriceNotMatchRule, Description = description };
        }

        private static FetchPriceResult priceNotFound(HttpStatusCode responseStatusCode)
        {
            return new FetchPriceResult() { Status = LinkActivityStatus.Failed_PriceNotFound, ResponseStatusCode = responseStatusCode, Description = "Please make sure that the link is still valid and has price" };
        }

        private static FetchPriceResult blockedError(HttpStatusCode responseStatusCode)
        {
            return new FetchPriceResult() { Status = LinkActivityStatus.Failed_LinkBlocked, ResponseStatusCode = responseStatusCode };
        }

        private static FetchPriceResult unavailableError(HttpStatusCode responseStatusCode)
        {
            return new FetchPriceResult() { Status = LinkActivityStatus.Failed_ServerUnavailable, ResponseStatusCode = responseStatusCode };
        }
        #endregion
    }

    public class FetchPriceResult
    {
        public double Price { get; set; }

        public HttpStatusCode ResponseStatusCode { get; set; }

        public LinkActivityStatus Status { get; set; }
        public string Description { get; set; }

        public string StatusDescription { get { return this.Status.ToString(); } }

        public string DescriptionPrice { get { return $"Raw Price was: {Price}"; } }
    }
}
