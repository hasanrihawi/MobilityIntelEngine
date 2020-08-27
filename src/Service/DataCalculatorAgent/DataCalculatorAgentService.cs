using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.AppSettings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq;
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
        public readonly SpecificationCalculator specificationCalculator;
        private readonly ISpecificationHourlyService specificationHourlyService;

        public DataCalculatorAgentService(IOptions<AppSettings> options,
            IRawPricesService rawPricesService,
            ILinksService linksService,
            ILinkActivitiesService linkActivitiesService,
            ISpecificationHourlyService specificationHourlyService,
            IRawPriceSummaryService rawPriceSummaryService)
        {
            this.appSettings = options.Value;
            this.linksService = linksService;
            this.rawPricesService = rawPricesService;
            this.linkActivitiesService = linkActivitiesService;
            this.rawPriceSummaryService = rawPriceSummaryService;
            this.specificationHourlyService = specificationHourlyService;
            specificationCalculator = new SpecificationCalculator(rawPriceSummaryService, specificationHourlyService);
        }

        public async Task<DataCalculatorAgentResult> Process()
        {
            DataCalculatorAgentResult result = new DataCalculatorAgentResult();

            this.Log().LogInformation($"Calculator agent just started!!");

            try
            {
                await specificationCalculator.Process();
            }
            catch (Exception ex)
            {
                result.Errors.Add(ex.Message);
                this.Log().LogError("HourlyPrices", ex);
            }

            return result;
        }


    }
}
