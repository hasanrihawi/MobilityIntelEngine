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
                request.Timeout = 20000;
                using HttpWebResponse response = (HttpWebResponse)request.GetResponse();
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
                request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate| DecompressionMethods.Brotli;
            }
            else if (link.ProviderName.Equals("Bestbuy"))
            {
                request.Headers.Add("User-Agent", "PostmanRuntime/7.26.8");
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
    }
}
