using com.API.Models;
using com.Shared.Core;
using Microsoft.Extensions.Logging;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.IO;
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
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(link.URL);
                request.Headers.Add("accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9");
                //request.Headers.Add("accept-encoding", "gzip, deflate");
                //request.Headers.Add("Accept-language", "en-US,en;q=0.9");
                //request.Headers.Add("cache-control", "max-age=0");
                //request.Headers.Add("Cookie", "session-id=130-3320830-5034411; session-id-time=2082787201l; i18n-prefs=USD; ubid-main=135-7674598-2345725; x-wl-uid=1JPDZ8QKJmHyMEl0Z0abatYoQD8P3XRZlw2gjoJcsPYFiJXCiiS8mem4/LmXOopBTGgdpZNuvmXk=; session-token=PTOla+XNM36s3yo1zxQreKMv6Hj3UxVxAnaCDPluofXk7vBjEPycItV2pyP8EyMrd4jEJTKcDvOp0u9/Bwt5fpozf0taH/QUwugRBvMNaXNiVOJUsc0OXqv8nvYR5CYbV48kH/ON9+tRveQZtrdi7qZV3JWa3UXXn6Ge7uSVi5jUdLtVgHHBfHx1mI2iqPNy");
                //request.Headers.Add("sec-fetch-mode", "navigate");
                //request.Headers.Add("sec-fetch-site", "same-origin");
                //request.Headers.Add("sec-fetch-user", "1");
                //request.Headers.Add("upgrade-insecure-requests", "1");
                //request.Headers.Add("User-Agent", "Mozilla/6.0 (iPad; U; CPU OS 3_2 like Mac OS X; en-us) AppleWebKit/531.21.10 (KHTML, like Gecko) Version/4.0.4 Mobile/7B334b Safari/531.21.102011-10-16 20:23:10");
                //request.Headers.Add("referer", link.URL);

                request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
                using HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                if (response.StatusCode == HttpStatusCode.NotFound)
                    return pageNotFound();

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
                    var findStrtIndex = contentPage.IndexOf(link.ProviderStartText);
                    var strtIndex = findStrtIndex + link.ProviderStartText.Length;
                    var endIndex = contentPage.IndexOf(link.ProviderEndText, strtIndex);

                    if (findStrtIndex <= 0 || endIndex <= 0)
                    {
                        if (isBlocked(contentPage))
                            return blockedError(response.StatusCode);
                        else
                            return priceNotFound(response.StatusCode);
                    }


                    var pricePlace = contentPage.Substring(strtIndex, endIndex - strtIndex);
                    var match = Regex.Match(pricePlace, link.ProviderPriceExpressions);

                    if (match.Success)
                    {
                        FetchPriceResult finalResult = new FetchPriceResult();
                        finalResult.Price = Convert.ToDouble(match.Value);
                        finalResult.Status = LinkActivityStatus.Success;
                        finalResult.ResponseStatusCode = response.StatusCode;
                        return finalResult;
                    }
                    else
                    {
                        if (isBlocked(contentPage))
                            return blockedError(response.StatusCode);
                        else
                            return priceNotFound(response.StatusCode);
                    }
                }

                return priceNotFound(response.StatusCode);
            }
            catch (Exception ex)
            {
                typeof(FetchRawPrice).Log().LogError(ex, ex.Message);
                return unexpectedError();
            }
        }

        private static bool isBlocked(string contentPage)
        {
            return contentPage.Contains("Enter the characters you see below", StringComparison.InvariantCultureIgnoreCase) &&
                contentPage.Contains("Type the characters you see in this image", StringComparison.InvariantCultureIgnoreCase);
        }

        private static FetchPriceResult pageNotFound()
        {
            return new FetchPriceResult() { Status = LinkActivityStatus.Failed_PageNotFound, ResponseStatusCode = HttpStatusCode.NotFound };
        }

        private static FetchPriceResult unexpectedError()
        {
            return new FetchPriceResult() { Status = LinkActivityStatus.Failed_UnexpectedError };
        }

        private static FetchPriceResult priceNotFound(HttpStatusCode responseStatusCode)
        {
            return new FetchPriceResult() { Status = LinkActivityStatus.Failed_PriceNotFound, ResponseStatusCode = responseStatusCode };
        }

        private static FetchPriceResult blockedError(HttpStatusCode responseStatusCode)
        {
            return new FetchPriceResult() { Status = LinkActivityStatus.Failed_LinkBlocked, ResponseStatusCode = responseStatusCode };
        }
    }

    public class FetchPriceResult
    {
        public double Price { get; set; }
        public HttpStatusCode ResponseStatusCode { get; set; }
        public LinkActivityStatus Status { get; set; }
    }
}
