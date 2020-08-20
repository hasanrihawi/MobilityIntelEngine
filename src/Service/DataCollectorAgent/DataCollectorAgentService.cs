using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.AppSettings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace com.Service.DataCollectorAgent
{
    public class DataCollectorAgentService : IDataCollectorAgentService
    {
        public readonly AppSettings appSettings;
        public readonly ILinksService linksService;
        public readonly IRawPricesService rawPricesService;
        public readonly ILinkActivitiesService linkActivitiesService;

        public DataCollectorAgentService(IOptions<AppSettings> options,
            IRawPricesService rawPricesService,
            ILinksService linksService,
            ILinkActivitiesService linkActivitiesService)
        {
            this.appSettings = options.Value;
            this.linksService = linksService;
            this.rawPricesService = rawPricesService;
            this.linkActivitiesService = linkActivitiesService;
        }

        public async Task<Dictionary<string, int>> Process()
        {
            this.Log().LogInformation($"Start processing");
            Dictionary<string, int> errors = new Dictionary<string, int>();
            List<LinkForAgent> links = new List<LinkForAgent>();

            do
            {
                links = await getLinkToProcess();
                foreach (var link in links)
                {
                    try
                    {
                        this.Log().LogDebug($"Start Fetch Price for LinkId {link.Id}, linkUrl: {link.URL}");
                        var linkResult = await FetchRawPrice.Process(link);

                        //for (int i = 0; i < 100000; i++)
                        //{
                        //    var temp = await FetchRawPrice.Process(link);
                        //    if (temp.Price == 0)
                        //    {
                        //        this.Log().LogInformation($"Price is 0");
                        //    }

                        //    var mi = new Random(0).Next(0, 2000);
                        //    Thread.Sleep(TimeSpan.FromMilliseconds(mi));
                        //}

                        this.Log().LogDebug($"End Fetch Price, LinkId {link.Id}, Status: {linkResult.Status}, Price: {linkResult.Price}, ResponseStatusCode: {linkResult.ResponseStatusCode}");

                        var activityForAdd = new LinkActivityForAdd() { LinkId = link.Id, Status = Convert.ToInt32(linkResult.Status), ResponseStatus = Convert.ToInt32(linkResult.ResponseStatusCode) };
                        var activityForReturn = await linkActivitiesService.Add<LinkActivityForReturn, LinkActivityForAdd>(activityForAdd);


                        if (linkResult.Status == LinkActivityStatus.Failed_LinkBlocked)
                        {
                            addError(errors, link);
                            continue;
                        }

                        if (linkResult.Status == LinkActivityStatus.Success)
                        {
                            await addingRawPrice(link, linkResult);
                            await setNextTime(link);
                        }
                    }
                    catch (Exception ex)
                    {
                        this.Log().LogError($"Error linkId: {link.Id}, linkUrl: {link.URL}", ex);
                    }
                }
            } while (links.Any());

            return errors;
        }

        private async Task setNextTime(LinkForAgent link)
        {
            if (link.ProviderIsMixedIterations)
            {
                var min = link.ProviderIterationPeriodByMinutes / 2;
                var max = link.ProviderIterationPeriodByMinutes;
                var iterationPeriodByMinutes = new Random().Next(min, max);

                link.NextTime = DateTime.UtcNow.AddMinutes(iterationPeriodByMinutes);
            }
            else
            {
                link.NextTime = DateTime.UtcNow.AddMinutes(link.ProviderIterationPeriodByMinutes);
            }

            var isBooked = await linksService.BookingLink<LinkForAgent>(link);

            this.Log().LogDebug($"Set New NextTime : {link.NextTime}, LinkId: {link.Id} ");
        }

        private async Task addingRawPrice(LinkForAgent link, FetchPriceResult linkResult)
        {
            var priceForAdd = new RawPriceForAdd() { LinkId = link.Id, SpecificationId = link.SpecificationId, Price = linkResult.Price };
            var priceForReturn = await rawPricesService.Add<RawPriceForReturn, RawPriceForAdd>(priceForAdd);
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
            foreach (var link in LinkBag.Result)
            {
                link.NextTime = DateTime.UtcNow.AddMinutes(appSettings.DataCollectorAgentSettings.TimeOutByMinutes);
                var isBooked = await linksService.BookingLink<LinkForAgent>(link);
                if (isBooked)
                {
                    links.Add(link);
                }
                else
                {
                    this.Log().LogDebug($"Already link is booked LinkId: {link.Id}");
                }
                //isBooked = await linksService.BookingLink<LinkForAgent>(link);
            }

            this.Log().LogDebug($"Total Links Count (Ready To Process): {links.Count}");
            return links;
        }
    }
}
