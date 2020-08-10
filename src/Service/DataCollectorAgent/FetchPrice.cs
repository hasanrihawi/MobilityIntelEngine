using com.API.Models;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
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
            using HttpClient client = new HttpClient();
            //client.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml");
            //client.DefaultRequestHeaders.Add("*Accept-Encoding*", "gzip, deflate, br");
            using HttpResponseMessage response = await client.GetAsync(link.URL);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return pageNotFound();

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var contentPage = await response.Content.ReadAsStringAsync();
                var strtIndex = contentPage.IndexOf(link.ProviderStartText) + link.ProviderStartText.Length;
                var endIndex = contentPage.IndexOf(link.ProviderEndText, strtIndex);

                if (strtIndex <= 0 || endIndex <= 0)
                    return priceNotFound();

                var pricePlace = contentPage.Substring(strtIndex, endIndex - strtIndex);
                var match = Regex.Match(pricePlace, link.ProviderPriceExpressions);

                if (match.Success)
                {
                    FetchPriceResult finalResult = new FetchPriceResult();
                    finalResult.Price = Convert.ToDecimal(match.Value);
                    finalResult.Status = LinkActivityStatus.Success;
                    return finalResult;
                }
                else
                {
                    return priceNotFound();
                }
            }

            return priceNotFound();
        }


        private static FetchPriceResult pageNotFound()
        {
            return new FetchPriceResult() { Status = LinkActivityStatus.Failed_PageNotFound };
        }

        private static FetchPriceResult priceNotFound()
        {
            return new FetchPriceResult() { Status = LinkActivityStatus.Failed_PriceNotFound };
        }
    }

    public class FetchPriceResult
    {
        public decimal Price { get; set; }
        public LinkActivityStatus Status { get; set; }
    }
}
