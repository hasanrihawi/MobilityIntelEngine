using com.API.Models;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace com.Service.DataCollectorAgent
{
    internal class FetchPrice
    {
        public static async Task<FetchPriceResult> Process(LinkForAgent link)
        {
            try
            {
                using HttpClient client = new HttpClient();
                using HttpResponseMessage response = await client.GetAsync(link.URL);

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    return pageNotFound();

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var contentPage = await response.Content.ReadAsStringAsync();
                    var strtIndex = contentPage.IndexOf(link.ProviderStartText) + link.ProviderStartText.Length;
                    var endIndex = contentPage.IndexOf(link.ProviderEndText, strtIndex);

                    if (strtIndex <= 0 || endIndex <= 0)
                        return priceNotFound(response.StatusCode);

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
                        return priceNotFound(response.StatusCode);
                    }
                }

                return priceNotFound(response.StatusCode);
            }
            catch (Exception)
            {
                return unexpectedError();
            }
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
    }

    public class FetchPriceResult
    {
        public double Price { get; set; }
        public HttpStatusCode ResponseStatusCode { get; set; }
        public LinkActivityStatus Status { get; set; }
    }
}
