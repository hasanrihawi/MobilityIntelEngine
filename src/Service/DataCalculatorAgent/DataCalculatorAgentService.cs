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
        private readonly IEditionMonthlyService editionMonthlyService;

        private readonly IEditionsService editionsService;
        public readonly IRawPriceSummaryService rawPriceSummaryService;

        public readonly CalcSpecificationHourly calcSpecificationHourly;
        public readonly CalcSpecificationDaily calcSpecificationDaily;
        public readonly CalcSpecificationMonthly calcSpecificationMonthly;

        public readonly CalcBrandHourly calcBrandHourly;

        public IBrandsHourlyService BrandsDailyService { get; }

        public DataCalculatorAgentService(IOptions<AppSettings> options,
            IRawPricesService rawPricesService,
            ILinksService linksService,
            ILinkActivitiesService linkActivitiesService,

            ISpecificationHourlyService specificationHourlyService,
            ISpecificationDailyService specificationDailyService,
            ISpecificationMonthlyService specificationMonthlyService,

            IEditionHourlyService editionHourlyService,
            IEditionDailyService editionDailyService,
            IEditionMonthlyService editionMonthlyService,

            IBrandsHourlyService brandsDailyService,

            IEditionsService editionsService,
            IRawPriceSummaryService rawPriceSummaryService)
        {
            this.appSettings = options.Value;
            this.linksService = linksService;
            this.rawPricesService = rawPricesService;
            this.linkActivitiesService = linkActivitiesService;
            this.editionMonthlyService = editionMonthlyService;
            BrandsDailyService = brandsDailyService;
            this.editionsService = editionsService;
            this.rawPriceSummaryService = rawPriceSummaryService;

            calcSpecificationHourly = new CalcSpecificationHourly(rawPriceSummaryService, editionHourlyService, specificationHourlyService, editionsService);
            calcSpecificationDaily = new CalcSpecificationDaily(rawPriceSummaryService, editionDailyService, specificationDailyService);
            calcSpecificationMonthly = new CalcSpecificationMonthly(rawPriceSummaryService, editionMonthlyService, specificationMonthlyService);
            calcBrandHourly = new CalcBrandHourly(rawPriceSummaryService, brandsDailyService);
        }

        public async Task<DataCalculatorAgentResult> Process()
        {
            DataCalculatorAgentResult result = new DataCalculatorAgentResult();

            this.Log().LogInformation($"Calculator agent just started!!");

            try
            {
                await calcSpecificationHourly.Run();
            }
            catch (Exception ex)
            {
                result.Errors.Add(ex.Message);
                this.Log().LogError("calcSpecificationHourly", ex);
            }


            try
            {
                await calcSpecificationDaily.Run();
            }
            catch (Exception ex)
            {
                result.Errors.Add(ex.Message);
                this.Log().LogError("calcSpecificationDaily", ex);
            }


            try
            {
                await calcSpecificationMonthly.Run();
            }
            catch (Exception ex)
            {
                result.Errors.Add(ex.Message);
                this.Log().LogError("calcSpecificationMonthly", ex);
            }


            try
            {
                await calcBrandHourly.Run();
            }
            catch (Exception ex)
            {
                result.Errors.Add(ex.Message);
                this.Log().LogError("calcBrandHourly", ex);
            }


            return result;
        }
    }
}
