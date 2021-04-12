using Amazon.CloudWatch;
using com.API.Models;
using com.Service.Helper;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.AppSettings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Diagnostics;
using System.Linq;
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
        private readonly ISpecificationsService specificationsService;
        private readonly IAmazonCloudWatch amazonCloudWatch;
        public readonly IRawPriceSummaryService rawPriceSummaryService;

        public readonly CalcHourly calcHourly;
        public readonly CalcDaily calcDaily;
        public readonly CalcMonthly calcMonthly;

        public readonly CalcBrandHourly calcBrandHourly;

        private static MarketForReturn market = null;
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
            ISpecificationsService specificationsService,
            IAmazonCloudWatch _amazonCloudWatch,
            IMarketService marketService,
            IRawPriceSummaryService rawPriceSummaryService)
        {
            this.appSettings = options.Value;
            this.linksService = linksService;
            this.rawPricesService = rawPricesService;
            this.linkActivitiesService = linkActivitiesService;
            this.editionMonthlyService = editionMonthlyService;
            BrandsDailyService = brandsDailyService;
            this.editionsService = editionsService;
            this.specificationsService = specificationsService;
            amazonCloudWatch = _amazonCloudWatch;
            this.rawPriceSummaryService = rawPriceSummaryService;

            if (market == null)
            {
                market = marketService.Find<MarketForReturn>().GetAwaiter().GetResult().Result.First();
            }

            calcHourly = new CalcHourly(rawPriceSummaryService, editionHourlyService, specificationHourlyService, marketService, specificationsService, editionsService);
            calcDaily = new CalcDaily(rawPriceSummaryService, editionDailyService, specificationDailyService);
            calcMonthly = new CalcMonthly(rawPriceSummaryService, editionMonthlyService, specificationMonthlyService);
            calcBrandHourly = new CalcBrandHourly(rawPriceSummaryService, brandsDailyService, market);


        }

        public async Task<DataCalculatorAgentResult> Process()
        {
            DataCalculatorAgentResult result = new DataCalculatorAgentResult();

            //var temp = new DateTime(2021, 4, 10, 2, 0, 0);
            //var nextTemp = temp.GetNextActiveHour(market);

            this.Log().LogInformation($"Calculator agent just started!!");
            var sw = Stopwatch.StartNew();

            try
            {
                var swCalcHourly = Stopwatch.StartNew();
                await calcHourly.Run();
                swCalcHourly.Stop();
                this.Log().LogInformation($"Stopwatch - calcHourly: {swCalcHourly.Elapsed.TotalSeconds}");
            }
            catch (Exception ex)
            {
                result.Errors.Add(ex.Message);
                this.Log().LogError(ex, "calcHourly");
            }


            try
            {
                var swCalcDaily = Stopwatch.StartNew();
                await calcDaily.Run();
                swCalcDaily.Stop();
                this.Log().LogInformation($"Stopwatch - calcDaily: {swCalcDaily.Elapsed.TotalSeconds}");
            }
            catch (Exception ex)
            {
                result.Errors.Add(ex.Message);
                this.Log().LogError(ex, "calcDaily");
            }


            try
            {
                var swCalcMonthly = Stopwatch.StartNew();
                await calcMonthly.Run();
                swCalcMonthly.Stop();
                this.Log().LogInformation($"Stopwatch - calcMonthly: {swCalcMonthly.Elapsed.TotalSeconds}");
            }
            catch (Exception ex)
            {
                result.Errors.Add(ex.Message);
                this.Log().LogError(ex, "calcMonthly");
            }


            try
            {
                var swCalcBrandHourly = Stopwatch.StartNew();
                await calcBrandHourly.Run();
                swCalcBrandHourly.Stop();
                this.Log().LogInformation($"Stopwatch - calcBrandHourly: {swCalcBrandHourly.Elapsed.TotalSeconds}");
            }
            catch (Exception ex)
            {
                result.Errors.Add(ex.Message);
                this.Log().LogError(ex, "calcBrandHourly");
            }

            sw.Stop();

            this.Log().LogInformation($"Stopwatch - CalculatorAgent Full Run: {sw.Elapsed.TotalSeconds}");
            await amazonCloudWatch.PushCalculatorMetricsAsync(sw.Elapsed.TotalSeconds);

            return result;
        }

        public bool CanRunNow()
        {
            //return DateTime.UtcNow.Hour >= market.OpenAT.Hours &&
            //        DateTime.UtcNow.Hour <= 23/*market.CloseAt.Add(TimeSpan.FromHours(3)).Hours*/;

            return true;// allow's to run overday
        }
    }
}
