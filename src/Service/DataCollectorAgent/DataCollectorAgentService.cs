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

        private static DataCollectorAgentResult agentResult = new DataCollectorAgentResult();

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
                Parallel.ForEach(links, link =>
                 {
                     var linkResult = FetchRawPrice.Process(link).Result;
                     linkResult = evaluateLinkResult(link, linkResult);
                     linkResults.TryAdd(link, linkResult);
                 });
                sw.Stop();
                times.Add(sw.Elapsed);
                sw = Stopwatch.StartNew();
                foreach (var result in linkResults)
                {
                    try
                    {
                        await setNextTime(result.Key, result.Value);
                        await saveActivity(result);

                        switch (result.Value.Status)
                        {
                            case LinkActivityStatus.Success:
                                addSuccess(result.Key);
                                await addingRawPrice(result.Key, result.Value);
                                break;

                            case LinkActivityStatus.Failed_PriceOutOfRange:
                                //await addingRawPrice(result.Key, result.Value);
                                break;

                            //case LinkActivityStatus.Failed_PriceNotMatchRule:
                            //case LinkActivityStatus.Failed_PriceNotFound:
                            //case LinkActivityStatus.Failed_PageNotFound:
                            //    break;

                            case LinkActivityStatus.Failed_UnexpectedError:
                            case LinkActivityStatus.Failed_ServerUnavailable:
                            case LinkActivityStatus.Failed_LinkBlocked:
                                addError(result.Key);
                                break;
                        }
                        await unitOfWork.CompleteAsync();

                    }
                    catch (Exception ex)
                    {
                        this.Log().LogError(ex, $"{result.Key.ProviderName} -  Error linkId: {result.Key.Id}");
                    }
                }


                sw.Stop();
                times.Add(sw.Elapsed);
                if (!CanRunNow() || hasMaxErrors())
                    break;

            } while (links.Any());

            return agentResult;
        }



        #region Private Method

        private FetchPriceResult evaluateLinkResult(LinkForAgent link, FetchPriceResult linkResult)
        {
            if (linkResult.Status != LinkActivityStatus.Success)
                return linkResult;

            if (link.SpecificationCurrentAverage == 0)
                return linkResult;

            if (link.ForceRead)
                return linkResult;

            var specPrice = link.SpecificationCurrentAverage;
            var linkPrice = linkResult.Price;

            var diff = Math.Abs(linkPrice - specPrice);

            var persentage = Math.Round((diff / specPrice) * 100, 2);

            if (persentage <= 70)
                return linkResult;
            else
            {
                var desc = $"Spec: {specPrice}, Link: {linkPrice}, Diff: {persentage}%";

                this.Log().LogInformation($"Failed_PriceOutOfRange SepcId: {link.SpecificationId}-{desc}");

                return new FetchPriceResult()
                {
                    Price = linkResult.Price,
                    Status = LinkActivityStatus.Failed_PriceOutOfRange,
                    ResponseStatusCode = linkResult.ResponseStatusCode,
                    Description = desc
                };
            }

        }

        private async Task saveActivity(KeyValuePair<LinkForAgent, FetchPriceResult> result)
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
                activityForAdd.Description = result.Value.DescriptionPrice;
            else
                activityForAdd.Description = result.Value.Description;

            await linkActivitiesService.Add<LinkActivityForReturn, LinkActivityForAdd>(activityForAdd, false);
        }

        private async Task setNextTime(LinkForAgent link, FetchPriceResult fetchPriceResult)
        {
            var status = fetchPriceResult.Status;
            var nextTime = link.ProviderIterationPeriodByMinutes;

            link.LastCall = DateTime.UtcNow;
            link.LastStatus = Convert.ToInt32(status);
            link.LastActivityDescription = fetchPriceResult.Description;

            if (link.ProviderIsMixedIterations)
            {
                var min = link.ProviderIterationPeriodByMinutes / 2;
                var max = link.ProviderIterationPeriodByMinutes;
                nextTime = new Random().Next(min, max);
            }


            if (status == LinkActivityStatus.Success)
            {
                link.LastActivityDescription = fetchPriceResult.DescriptionPrice;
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
            else if (status == LinkActivityStatus.Failed_PriceOutOfRange)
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

        private void addError(LinkForAgent link)
        {
            if (agentResult.ProviderBlocked.ContainsKey(link.ProviderName))
            {
                agentResult.ProviderBlocked[link.ProviderName] += 1;
            }
            else
            {
                agentResult.ProviderBlocked.Add(link.ProviderName, 1);
            }
        }

        private void addSuccess(LinkForAgent link)
        {
            if (agentResult.ProviderSuccess.ContainsKey(link.ProviderName))
            {
                agentResult.ProviderSuccess[link.ProviderName] += 1;
            }
            else
            {
                agentResult.ProviderSuccess.Add(link.ProviderName, 1);
            }
        }

        private bool hasMaxErrors()
        {
            return agentResult.ProviderBlocked.Any(c => c.Value >= appSettings.DataCollectorAgentSettings.MaxErrorsByProvider);
        }

        private async Task<List<LinkForAgent>> getLinksToProcess()
        {
            var LinkBag = await linksService.GetReadyToProcess<LinkForAgent>(appSettings);

            var providers = await memoryCache.GetOrCreate($"DataCollectorAgentService_ProvidersList", async entry =>
            {
                entry.SetAbsoluteExpiration(TimeSpan.FromHours(1));

                var providersResult = await providersService.GetAll();
                return providersResult.Result;
            });

            ///defualt value (do not exclude any provider)
            int[] excludedProviderId = new int[] { -1 };

            if (hasMaxErrors())
            {
                var blockedProviderNames = agentResult.ProviderBlocked.Where(c => c.Value >= appSettings.DataCollectorAgentSettings.MaxErrorsByProvider).Select(c => c.Key);
                excludedProviderId = providers.Where(c => blockedProviderNames.Contains(c.Name)).Select(c => Convert.ToInt32(c.Id)).ToArray();
            }

            List<LinkForAgent> links = await linksService.BookLinks(excludedProviderId);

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
        #endregion

        public bool CanRunNow()
        {
            return DateTime.UtcNow.Hour >= market.OpenAT.Hours &&
                    DateTime.UtcNow.Hour <= market.CloseAt.Hours;
        }

        //99ea13ae-2e16-4aca-b399-75cc45e4f962
        public async Task<FetchPriceResult> ProcessLinkByReferenceId(string refId)
        {

            var link = await linksService.GetLinkByRefId<LinkForAgent>(Guid.Parse(refId));
            var linkResult = await FetchRawPrice.Process(link);
            linkResult = evaluateLinkResult(link, linkResult);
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
