using com.Service.Interfaces;
using com.Shared.Core.AppSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.DataCalculatorAgent
{
    public class DataCalculatorAgentService : IDataCalculatorAgentService
    {
        public readonly AppSettings appSettings;
        public readonly ILinksService linksService;
        public readonly IRawPricesService rawPricesService;
        public readonly ILinkActivitiesService linkActivitiesService;
        public readonly IRawPriceSummaryService rawPriceSummaryService;

        public DataCalculatorAgentService(IOptions<AppSettings> options,
            IRawPricesService rawPricesService,
            ILinksService linksService,
            ILinkActivitiesService linkActivitiesService,
            IRawPriceSummaryService rawPriceSummaryService)
        {
            this.appSettings = options.Value;
            this.linksService = linksService;
            this.rawPricesService = rawPricesService;
            this.linkActivitiesService = linkActivitiesService;
            this.rawPriceSummaryService = rawPriceSummaryService;
        }

        public async Task<DataCalculatorAgentResult> Process()
        {
            var from = new DateTime(2020, 8, 18, 0, 0, 0);
            var end = new DateTime(2020, 8, 23, 23, 0, 0);

            var summary = await rawPriceSummaryService.RawPriceSummariesByHours(from, end);



            throw new Exception();
        }
    }
}
