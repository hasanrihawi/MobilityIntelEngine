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
                //client.DefaultRequestHeaders.Add("cookie", "session-id=138-6660915-8178364; ubid-main=130-4082022-7105506; session-id-time=2082787201l; lc-main=en_US; aws-priv=eyJ2IjoxLCJldSI6MCwic3QiOjB9; aws-target-static-id=1535881853071-935296; aws-target-data=%7B%22support%22%3A%221%22%7D; s_fid=6B2104FEAE708601-04AD99FB46551D7A; at-main=Atza|IwEBIP7uxyvoeChloRmlryZVjo0Q7nOONMmx2IVBkumxytJ24vFK9In64ahlaLwzvlZZ3PPNBr0i6Yqb3B-k0nGi3pIigjNLjuIbarJLkNyqykvB9xCMQrKH6O1lzymoRWcW1xtdlKBs3wGCI4d_tOSW5n2xbc2CzhEHiXhAxq6ko_OmDT5Gjo8JQq7YC4Ddo2r-LfrBYu3ckwf4Gbg352y9tJEJZ7nmu-YZZqXd1uHdLcwOQ_6FhX0C9lSIpZhzPjBOkcB4yeDPZx2nvzq8-RbGPaTIS03cSmOxu259tIWC40Zy1JhDucGimN0Rf0u7VotZNteVG8YBwVIwczL_mAT7q7s5aUw9qDB8wX0qJ_XxqRFaUPtmSD7pp1_jcds4yhjW4Epe8Yv-OmtvdmpdVmEosAo_; sess-at-main='id5HawbBypn64dXrK7QYNYlVzGqlfnTmoz116XiNVeQ='; sst-main=Sst1|PQEL5BEuq5NCH6RVl4AlmBnAC-2kJeWtpQ4dN_kpZ7Uy7KLWob425qKztdXkSIpL3YALg5G5wCEDAtlcTpVOMpUhm6DPW8vCH0zV_Qn-IZMGw-mWgiQ09Ryd86ZEk7BvvBRax1LAMQ1Jm9MFev7kwYgCRgci5UESfjUbo7naC_UCwh8KFdF9eRO_8uFvyY1UC_-PyIwyzPx-e0ENRGQloPvyQgl-PiRAIx-C4So8wApUHPN1KqzGOrYK-YXYEomCPSaCY57zP-k-7SIzfjRWW4k6E7QgZKppASwOThasGOk1l0MfMwbH4D2ICbj6k2YUi_VytljqBy3yTNWGOFjJWfDSrA; i18n-prefs=USD; aws-ubid-main=670-1585384-3654678; aws-business-metrics-last-visit=1554567749321; regStatus=registered; sp-cdn='L5Z9:TR'; __utma=194891197.1723343739.1555617115.1555617115.1555617115.1; s_pers=%20s_fid%3D6AFCD7243A2932E5-2B9CA2A397D88C18%7C1691343225013%3B%20s_dl%3D1%7C1533578625014%3B%20gpv_page%3DUS%253AAZ%253AFBA-overview-sel%7C1533578625017%3B%20s_ev15%3D%255B%255B%2527www.google.com.tr%2527%252C%25271533461459449%2527%255D%252C%255B%2527www.google.com.tr%2527%252C%25271533461468521%2527%255D%252C%255B%2527www.google.com.tr%2527%252C%25271533461486200%2527%255D%252C%255B%2527SCSOAlogin%2527%252C%25271533476824840%2527%255D%252C%255B%2527Google%2527%252C%25271533576825020%2527%255D%255D%7C1691343225020%3B%20s_vnum%3D1965462467309%2526vn%253D3%7C1965462467309%3B%20s_invisit%3Dtrue%7C1556568051307%3B%20s_nr%3D1556566251311-Repeat%7C1564342251311%3B; aws-target-visitor-id=1535881853074-56425.26_2; aws-account-alias=828580464553; s_sess=%20s_cc%3Dtrue%3B%20s_sq%3D%3B; s_cc=true; appstore-devportal-locale=en_US; x-wl-uid=1ud9DueLstg7/IX+zedZG7I+Gi/TnhNx6sjTXKjbQ5e5Cv/P6lbTmlmctwjG8xHz4yJJFLHbM2oE=; aws-userInfo=%7B%22arn%22%3A%22arn%3Aaws%3Aiam%3A%3A828580464553%3Auser%2Fdraow%22%2C%22alias%22%3A%22828580464553%22%2C%22username%22%3A%22draow%22%2C%22keybase%22%3A%22%22%2C%22issuer%22%3A%22http%3A%2F%2Fsignin.aws.amazon.com%2Fsignin%22%2C%22signinType%22%3A%22PUBLIC%22%7D; s_vn=1606664656791%26vn%3D39; s_dslv=1597076188374; s_nr=1597076188382-Repeat; session-token=d0z4fJah4y6o4uIjKCZQvkAFJIGgk4PemkzscRmGY+mQHvvKGCgK/FpKQJ7bVQuYeJq2QEId8tCv4m/EK2JG9yU7Se9Y7yZrhgIErBB8hbrxTBUpwvmA+KI5iUk254Jky1AhYIAYVPulHcu9jZTMXS0frID4UeZQhhjeMaF9y0Owc0f4TWgTk+VLkS8UQfW0; csm-hit=tb:7PQBKCNSTFK3BA5E5MGJ+s-7PQBKCNSTFK3BA5E5MGJ|1597162804603&t:1597162804603&adb:adblk_yes");
                //client.DefaultRequestHeaders.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/84.0.4147.105 Safari/537.36");
                //client.DefaultRequestHeaders.Add("authority", "www.amazon.com");
                //client.DefaultRequestHeaders.Add("accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9");
                //client.DefaultRequestHeaders.Add("accept-encoding", "gzip, deflate, br");
                //client.DefaultRequestHeaders.Add("cache-control", "max-age=0");
                //client.DefaultRequestHeaders.Add("sec-fetch-dest", "document");
                //client.DefaultRequestHeaders.Add("sec-fetch-mode", "navigate");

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
