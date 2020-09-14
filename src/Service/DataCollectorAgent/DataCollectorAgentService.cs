using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.AppSettings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Service.DataAccess.Model;
using System;
using System.Collections.Concurrent;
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

        public async Task<DataCollectorAgentResult> Process()
        {
            DataCollectorAgentResult agentResult = new DataCollectorAgentResult();

            this.Log().LogInformation($"The agent is starting");

            List<LinkForAgent> links = new List<LinkForAgent>();

            do
            {
                links = await getLinkToProcess();
                ConcurrentDictionary<LinkForAgent, FetchPriceResult> linkResults = new ConcurrentDictionary<LinkForAgent, FetchPriceResult>();

                Parallel.ForEach(links, async link =>
                {
                    this.Log().LogDebug($"Start Fetching Price for LinkId {link.Id}");
                    var linkResult = await FetchRawPrice.Process(link);
                    linkResults.TryAdd(link, linkResult);
                });


                foreach (var result in linkResults)
                {
                    try
                    {
                        this.Log().LogDebug($"End Fetch Price, LinkId {result.Key.Id}, Status: {result.Value.Status}, Price: {result.Value.Price}, ResponseStatusCode: {result.Value.ResponseStatusCode}");

                        var activityForAdd = new LinkActivityForAdd() { LinkId = result.Key.Id, Status = Convert.ToInt32(result.Value.Status), ResponseStatus = Convert.ToInt32(result.Value.ResponseStatusCode) };
                        var activityForReturn = await linkActivitiesService.Add<LinkActivityForReturn, LinkActivityForAdd>(activityForAdd);

                        if (result.Value.Status == LinkActivityStatus.Failed_LinkBlocked)
                        {
                            addError(agentResult.ProviderBlocked, result.Key);
                            continue;
                        }

                        if (result.Value.Status == LinkActivityStatus.Success)
                        {
                            addSuccess(agentResult.ProviderSuccess, result.Key);
                            await addingRawPrice(result.Key, result.Value);
                            await setNextTime(result.Key);
                        }
                    }
                    catch (Exception ex)
                    {
                        this.Log().LogError(ex, $"Error linkId: {result.Key.Id}");
                    }
                }

            } while (links.Any());

            return agentResult;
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

            await linksService.SetNextTime<LinkForAgent>(link);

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

        private void addSuccess(Dictionary<string, int> errors, LinkForAgent link)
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
                var newLink = await linksService.BookingLink<LinkForAgent>(link);
                //var isBooked = await linksService.BookingLink<LinkForAgent>(link);

                if (newLink != null)
                {
                    link.Timestamp = newLink.Timestamp;
                    links.Add(link);
                }
                else
                {
                    this.Log().LogDebug($"Already link is booked LinkId: {link.Id}");
                }

            }

            this.Log().LogDebug($"Total Links Count (Ready To Process): {links.Count}");
            return links;
        }
    }
}
