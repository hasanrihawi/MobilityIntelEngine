using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core.AppSettings;
using Microsoft.Extensions.Options;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.DataCollectorAgent
{
    public class DataCollectorAgentService : IDataCollectorAgentService
    {
        public readonly AppSettings appSettings;
        public readonly ILinksService linksService;
        public readonly IRowPricesService rowPricesService;
        public readonly ILinkActivitiesService linkActivitiesService;

        public DataCollectorAgentService(IOptions<AppSettings> options,
            IRowPricesService rowPricesService,
            ILinksService linksService,
            ILinkActivitiesService linkActivitiesService)
        {
            this.appSettings = options.Value;
            this.linksService = linksService;
            this.rowPricesService = rowPricesService;
            this.linkActivitiesService = linkActivitiesService;
        }

        public async Task<Dictionary<string, int>> Process()
        {
            Dictionary<string, int> errors = new Dictionary<string, int>();
            List<LinkForAgent> links = await getLinkToProcess();

            foreach (var link in links)
            {
                var linkResult = await FetchPrice.Process(link);

                var activityForAdd = new LinkActivityForAdd() { LinkId = link.Id, Status = Convert.ToInt32(linkResult.Status), ResponseStatus = Convert.ToInt32(linkResult.ResponseStatusCode) };
                var activityForReturn = await linkActivitiesService.Add<LinkActivityForReturn, LinkActivityForAdd>(activityForAdd);


                if (linkResult.Status == LinkActivityStatus.Failed_LinkBlocked)
                {
                    addError(errors, link);
                    continue;
                }


                var priceForAdd = new RowPriceForAdd() { LinkId = link.Id, SpecificationId = link.SpecificationId, Price = linkResult.Price };
                var priceForReturn = await rowPricesService.Add<RowPriceForReturn, RowPriceForAdd>(priceForAdd);
            }

            return errors;
        }

        private void addError(Dictionary<string, int> errors, LinkForAgent link)
        {
            if (errors.ContainsKey(link.ProviderName))
            {
                errors[link.ProviderName] += 1;
            }
            else
            {
                errors.Add(link.ProviderName, 1);
            }

        }

        private async Task<List<LinkForAgent>> getLinkToProcess()
        {
            List<LinkForAgent> links = new List<LinkForAgent>();
            var LinkBag = await linksService.GetActiveLinks<LinkForAgent>(appSettings);

            do
            {
                foreach (var link in LinkBag.Result)
                {
                    link.NextTime = DateTime.UtcNow.AddMinutes(appSettings.DataCollectorAgentSettings.TimeOutByMinutes);
                    var isBooked = await linksService.BookingLink<LinkForAgent>(link);
                    if (isBooked)
                    {
                        links.Add(link);
                    }
                }
            }
            while (LinkBag.Result.Any() && links.Count() == 0);///database has links but we didn't book


            return links;
        }
    }
}
