using Amazon.CloudWatch;
using AutoMapper;
using com.API.Models;
using com.Service.Helper;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.AppSettings;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace com.Service.DataCollectorAgent
{
    public class DataCollectorAgentService : IDataCollectorAgentService
    {
        public readonly AppSettings appSettings;
        public readonly ILinksService linksService;
        private readonly IWebHostEnvironment env;
        private readonly IAmazonCloudWatch amazonCloudWatch;
        private readonly IProvidersService providersService;
        private readonly IUnitOfWork unitOfWork;
        private readonly IMemoryCache memoryCache;
        private readonly IMapper mapper;
        public readonly IRawPricesService rawPricesService;
        public readonly ILinkActivitiesService linkActivitiesService;

        private static MarketForReturn market = null;

        public DataCollectorAgentService(IOptions<AppSettings> options,
            IRawPricesService rawPricesService,
            ILinksService linksService,
            IMarketService marketService,
            IWebHostEnvironment env,
            IAmazonCloudWatch _amazonCloudWatch,
            IProvidersService providersService,
            IUnitOfWork unitOfWork,
            IMemoryCache memoryCache,
            IMapper mapper,
            ILinkActivitiesService linkActivitiesService)
        {
            this.appSettings = options.Value;
            this.linksService = linksService;
            this.env = env;
            amazonCloudWatch = _amazonCloudWatch;
            this.providersService = providersService;
            this.unitOfWork = unitOfWork;
            this.memoryCache = memoryCache;
            this.mapper = mapper;
            this.rawPricesService = rawPricesService;
            this.linkActivitiesService = linkActivitiesService;

            if (market == null)
            {
                market = marketService.Find<MarketForReturn>().GetAwaiter().GetResult().Result.First();
            }
        }

        public async Task<DataCollectorAgentResult> Process()
        {
            DataCollectorAgentResult agentResult = new DataCollectorAgentResult();

            this.Log().LogInformation($"The agent is starting");

            List<LinkForAgent> links = new List<LinkForAgent>();

            do
            {
                List<TimeSpan> times = new List<TimeSpan>();

                var sw = Stopwatch.StartNew();
                links = await getLinksToProcess();
                sw.Stop();
                times.Add(sw.Elapsed);
                ConcurrentDictionary<LinkForAgent, FetchPriceResult> linkResults = new ConcurrentDictionary<LinkForAgent, FetchPriceResult>();

                sw = Stopwatch.StartNew();
                Parallel.ForEach(links, async link =>
                {
                    var linkResult = await FetchRawPrice.Process(link);
                    linkResults.TryAdd(link, linkResult);
                });
                sw.Stop();
                times.Add(sw.Elapsed);
                sw = Stopwatch.StartNew();
                foreach (var result in linkResults)
                {
                    try
                    {
                        await SaveActivity(result);
                        await setNextTime(result.Key, result.Value.Status);

                        switch (result.Value.Status)
                        {
                            case LinkActivityStatus.Success:
                                addSuccess(agentResult.ProviderSuccess, result.Key);
                                await addingRawPrice(result.Key, result.Value);

                                break;

                            //case LinkActivityStatus.Failed_PriceNotMatchRule:
                            //case LinkActivityStatus.Failed_PriceNotFound:
                            //case LinkActivityStatus.Failed_PageNotFound:
                            //    break;

                            case LinkActivityStatus.Failed_UnexpectedError:
                            case LinkActivityStatus.Failed_ServerUnavailable:
                            case LinkActivityStatus.Failed_LinkBlocked:
                                addError(agentResult.ProviderBlocked, result.Key);
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        this.Log().LogError(ex, $"Error linkId: {result.Key.Id}");
                    }
                }

                try
                {
                    await unitOfWork.CompleteAsync();
                }
                catch (Exception ex)
                {
                    this.Log().LogError(ex, $"Batch Update For Links Failed!");
                }
                sw.Stop();
                times.Add(sw.Elapsed);
                if (!CanRunNow() || hasMaxErrors(agentResult.ProviderBlocked))
                    break;

            } while (links.Any());

            return agentResult;
        }

        private async Task SaveActivity(KeyValuePair<LinkForAgent, FetchPriceResult> result)
        {
            // this.Log().LogDebug($"End Fetch Price, LinkId {result.Key.Id}, Status: {result.Value.Status}, Price: {result.Value.Price}, ResponseStatusCode: {result.Value.ResponseStatusCode}");

            var activityForAdd = new LinkActivityForAdd()
            {
                LinkId = result.Key.Id,
                Status = Convert.ToInt32(result.Value.Status),
                ResponseStatus = Convert.ToInt32(result.Value.ResponseStatusCode),
                ExecutionLatency = Convert.ToInt32((DateTime.UtcNow - result.Key.OriginalNextTime).TotalMinutes)
            };

            if (result.Value.Status == LinkActivityStatus.Success)
                activityForAdd.Description = $"Raw Price was: {result.Value.Price}";
            else
                activityForAdd.Description = result.Value.Description;

            await linkActivitiesService.Add<LinkActivityForReturn, LinkActivityForAdd>(activityForAdd, false);
        }

        public bool CanRunNow()
        {
            return DateTime.UtcNow.Hour >= market.OpenAT.Hours &&
                    DateTime.UtcNow.Hour <= market.CloseAt.Hours;
        }

        private async Task setNextTime(LinkForAgent link, LinkActivityStatus status)
        {
            var nextTime = link.ProviderIterationPeriodByMinutes;

            if (link.ProviderIsMixedIterations)
            {
                var min = link.ProviderIterationPeriodByMinutes / 2;
                var max = link.ProviderIterationPeriodByMinutes;
                nextTime = new Random().Next(min, max);
            }


            if (status == LinkActivityStatus.Success)
            {
                link.NextTime = DateTime.UtcNow.AddMinutes(nextTime);
            }
            else if (status == LinkActivityStatus.Failed_PriceNotFound)
            {
                link.NextTime = DateTime.UtcNow.AddMinutes(nextTime * appSettings.DataCollectorAgentSettings.PriceNotFoundIterationFactor);
            }
            else if (status == LinkActivityStatus.Failed_PageNotFound)
            {
                link.NextTime = DateTime.UtcNow.AddMinutes(nextTime * appSettings.DataCollectorAgentSettings.PageNotFoundIterationFactor);
            }
            else if (status == LinkActivityStatus.Failed_UnexpectedError)
            {
                link.NextTime = DateTime.UtcNow.AddMinutes(nextTime * appSettings.DataCollectorAgentSettings.UnexpectedErrorIterationFactor);
            }
            else if (status == LinkActivityStatus.Failed_PriceNotMatchRule)
            {
                link.NextTime = DateTime.UtcNow.AddMinutes(nextTime * appSettings.DataCollectorAgentSettings.UnexpectedErrorIterationFactor);
            }
            else
            {
                return;
            }

            await linksService.SetNextTime<LinkForAgent>(link);

            this.Log().LogDebug($"Set New NextTime : {link.NextTime}, LinkId: {link.Id} ");
        }

        private async Task addingRawPrice(LinkForAgent link, FetchPriceResult linkResult)
        {
            var priceForAdd = new RawPriceForAdd() { LinkId = link.Id, SpecificationId = link.SpecificationId, Price = linkResult.Price };
            var priceForReturn = await rawPricesService.Add<RawPriceForReturn, RawPriceForAdd>(priceForAdd, false);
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

        private bool hasMaxErrors(Dictionary<string, int> errors)
        {
            return errors.Any(c => c.Value >= appSettings.DataCollectorAgentSettings.MaxErrorsByProvider);
        }

        private async Task<List<LinkForAgent>> getLinksToProcess()
        {
            var LinkBag = await linksService.GetReadyToProcess<LinkForAgent>(appSettings);

            List<LinkForAgent> links = await linksService.BookLinks();

            var providers = await memoryCache.GetOrCreate($"ProvidersList", async entry =>
           {
               entry.SetAbsoluteExpiration(TimeSpan.FromHours(1));

               var providersResult = await providersService.GetAll();
               return providersResult.Result;
           });




            foreach (var link in links)
            {
                var provider = providers.First(c => c.Id == link.ProviderId);

                link.ProviderName = provider.Name;
                link.ProviderIsMixedIterations = provider.IsMixedIterations;
                link.ProviderIterationPeriodByMinutes = provider.IterationPeriodByMinutes;
                link.ProviderTemplates = mapper.Map<List<ProcessingTemplateForAgent>>(provider.Templates);
            }

            if (DateTime.UtcNow.Hour != market.OpenAT.Hours)
                if (links.Any())
                {
                    var avgLatency = links.Average(c => c.Latency.TotalSeconds);
                    avgLatency = Math.Min(avgLatency, TimeSpan.FromDays(1).TotalSeconds);
                    await amazonCloudWatch.PushMetricsAsync(LinkBag.TotalCount, avgLatency);
                }
                else
                {
                    await amazonCloudWatch.PushMetricsAsync(LinkBag.TotalCount, 0);
                }

            this.Log().LogDebug($"Total Links Count (Ready To Process): {links.Count}");
            return links;
        }

        //99ea13ae-2e16-4aca-b399-75cc45e4f962
        public async Task<FetchPriceResult> ProcessLinkByReferenceId(string refId)
        {

            var link = await linksService.GetLinkByRefId<LinkForAgent>(Guid.Parse(refId));
            var linkResult = await FetchRawPrice.Process(link);

            return linkResult;
        }


        public async Task<FetchPriceResult> ProcessURL(string url)
        {
            LinkForAgent linkForAgent = null;

            var providers = await providersService.Find<ProviderForReturn>();

            foreach (var provider in providers.Result)
            {
                if (url.Contains(provider.Name, StringComparison.InvariantCultureIgnoreCase))
                {
                    linkForAgent = new LinkForAgent();
                    linkForAgent.URL = url;
                    linkForAgent.ProviderName = provider.Name;
                    linkForAgent.ProviderTemplates = provider.Templates;
                    break;
                }
            }

            if (linkForAgent == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            var linkResult = await FetchRawPrice.Process(linkForAgent);

            return linkResult;
        }
    }
}
