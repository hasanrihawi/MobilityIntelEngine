using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Microsoft.Extensions.Logging;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.DataCalculatorAgent
{
    public class CalcHourly
    {
        private readonly IRawPriceSummaryService rawPriceSummaryService;
        private readonly ISpecificationHourlyService specificationHourlyService;
        private readonly IMarketService marketService;
        private readonly IEditionHourlyService editionHourlyService;
        private readonly IEditionsService editionsService;
        private List<RawPriceSpecHourly> rows = new List<RawPriceSpecHourly>();


        private DateTime specificationStart;
        private static MarketForReturn market = null;

        public CalcHourly(
                        IRawPriceSummaryService rawPriceSummaryService,
                        IEditionHourlyService editionHourlyService,
                        ISpecificationHourlyService specificationHourlyService,
                        IMarketService marketService,
                        IEditionsService editionsService)
        {
            this.rawPriceSummaryService = rawPriceSummaryService;
            this.specificationHourlyService = specificationHourlyService;
            this.marketService = marketService;
            this.editionHourlyService = editionHourlyService;
            this.editionsService = editionsService;

            if (market == null)
            {
                market = marketService.Find<MarketForReturn>().GetAwaiter().GetResult().Result.First();
            }
        }

        public async Task Run()
        {
            await HourlySpecificationPrices();
            await HourlyEditionPrices();
            await UpdateCurrentPrice();

        }

        public async Task HourlySpecificationPrices()
        {
            var specificationStart = getSpecificationFromDate();
            var specificationEnd = getEndDate(specificationStart);

            if (specificationEnd.Subtract(specificationStart).TotalHours == 0)
                return;

            rows = await rawPriceSummaryService.RawPriceSummariesByHours(specificationStart, specificationEnd);

            if (!rows.Any())
                return;

            ///hard refill zero values
            var priorPrices = await rawPriceSummaryService.RawPriceSummariesByHours(specificationStart.Subtract(TimeSpan.FromHours(16)), specificationEnd);
            priorPrices.AddRange(rows);
            refillPrices(rows, priorPrices);

            checkPrice(rows);

            try
            {
                List<SpecificationHourly> finalSpecResult = new List<SpecificationHourly>();

                foreach (var item in rows)
                {
                    finalSpecResult.Add(new SpecificationHourly()
                    {
                        SpecificationId = item.SpecificationId,
                        TimeFrame = new DateTime(item.Year, item.Month, item.Day, item.Hour, 0, 0),
                        AveragePrice = Math.Round(item.Avg, 2),
                    });
                }

                var batchs = finalSpecResult.GroupBy(item => new { item.TimeFrame });

                foreach (var batch in batchs)
                {
                    await specificationHourlyService.AddRang(batch.ToList());
                }
            }
            catch (Exception ex)
            {
                this.Log().LogError(ex, "HourlySpecificationPrices");
            }

            this.Log().LogInformation($"Finish Hourly Specification");
        }

        public async Task HourlyEditionPrices()
        {
            var editionStart = getEditionFromDate();
            var editionEnd = getEndDate(editionStart);

            if (editionEnd.Subtract(editionStart).TotalHours == 0)
                return;

            if (specificationStart.Subtract(editionStart).Hours != 0)
                rows = await rawPriceSummaryService.RawPriceSummariesByHours(editionStart, editionEnd);

            if (!rows.Any())
                return;

            ///hard refill zero values
            var priorPrices = await rawPriceSummaryService.RawPriceSummariesByHours(editionStart.Subtract(TimeSpan.FromHours(16)), editionEnd);
            refillPrices(rows, priorPrices);

            checkPrice(rows);

            try
            {
                List<EditionHourly> finalEditionResult = new List<EditionHourly>();
                var editions = rows.Where(c => c.Avg > 0).GroupBy(c => new { c.EditionId, c.Date });
                foreach (var item in editions)
                {
                    finalEditionResult.Add(new EditionHourly()
                    {
                        EditionId = item.Key.EditionId,
                        TimeFrame = new DateTime(item.Key.Date.Year, item.Key.Date.Month, item.Key.Date.Day, item.Key.Date.Hour, 0, 0),
                        AveragePrice = Math.Round(item.Average(c => c.Avg), 2),
                    });
                }

                await editionHourlyService.AddRang(finalEditionResult);
            }
            catch (Exception ex)
            {
                this.Log().LogError(ex, "HourlyEditionPrices");
            }

            this.Log().LogInformation($"Finish Hourly Edition");
        }


        public async Task UpdateCurrentPrice()
        {
            if (!rows.Any())
                return;

            var lastRecordOfDate = rows.OrderByDescending(c => c.Date).First().Date;

            var LastDateEditions = rows.Where(c => c.Avg > 0 && c.Date == lastRecordOfDate)
                              .GroupBy(c => new { c.EditionId, c.Date });

            foreach (var item in LastDateEditions.Where(c => c.Average(c => c.Avg) > 0))
            {
                try
                {
                    Edition entity = new Edition();
                    entity.Id = item.Key.EditionId;

                    entity.CurrentAverage = Math.Round(item.Average(c => c.Avg), 2);
                    entity.Close = entity.CurrentAverage;

                    if (rows.Any(c => c.EditionId == item.Key.EditionId && c.Date == lastRecordOfDate))
                        entity.Highest = Math.Round(rows.Where(c => c.EditionId == item.Key.EditionId && c.Date == lastRecordOfDate).Average(c => c.Max), 2);


                    if (rows.Any(c => c.EditionId == item.Key.EditionId && c.Date == lastRecordOfDate && c.Min > 0))
                        entity.Lowest = Math.Round(rows.Where(c => c.EditionId == item.Key.EditionId && c.Date == lastRecordOfDate && c.Min > 0).Average(c => c.Min), 2);

                    if (rows.Any(c => c.EditionId == item.Key.EditionId && c.Date == lastRecordOfDate && c.Open > 0))
                        entity.Open = Math.Round(rows.Where(c => c.EditionId == item.Key.EditionId && c.Date == lastRecordOfDate && c.Open > 0).Average(c => c.Open), 2);

                    entity.CalcRatio();

                    await editionsService.UpdatePrice(entity);
                }
                catch (Exception ex)
                {
                    this.Log().LogError(ex, $"UpdateCurrentPrice - Edition {item.Key.EditionId}");
                }
            }

            this.Log().LogInformation($"Finish Update CurrentPrice");
        }

        private DateTime getSpecificationFromDate()
        {
            DateTime? lastProcess = specificationHourlyService.GetLastDate();
            if (lastProcess.HasValue)
                return lastProcess.Value;
            else
            {
                var date = DateTime.UtcNow.CurrentUTC().AddDays(-3);

                var firstRow = rawPriceSummaryService.GetFirstDate();

                if (firstRow.HasValue)
                    date = firstRow.Value.AddHours(-1);

                return new DateTime(date.Year, date.Month, date.Day, date.Hour, 0, 0);
            }
        }

        private DateTime getEditionFromDate()
        {
            DateTime? lastProcess = editionHourlyService.GetLastDate();
            if (lastProcess.HasValue)
                return lastProcess.Value;
            else
            {
                var date = DateTime.UtcNow.CurrentUTC().AddDays(-3);

                var firstRow = rawPriceSummaryService.GetFirstDate();

                if (firstRow.HasValue)
                    date = firstRow.Value.AddHours(-1);

                return new DateTime(date.Year, date.Month, date.Day, date.Hour, 0, 0);
            }
        }

        private DateTime getEndDate(DateTime startPoint)
        {
            var currentDate = DateTime.UtcNow.CurrentUTC().AddHours(-1);
            if (currentDate.Subtract(startPoint).TotalHours > 16)
                currentDate = startPoint.AddHours(16);
            return new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, currentDate.Hour, 0, 0);

            //if (startPoint.Subtract(currentDate).TotalHours == 0)
            //    return startPoint;

            //var nextStep = startPoint.AddHours(1);

            //if(nextStep.Hour >= market.CloseAt.Hours)
            //{
            //    var workingHours = market.CloseAt.Hours - market.OpenAT.Hours;
            //    var offline = 24 - workingHours;
            //    nextStep = startPoint.AddHours(offline);
            //}

            //return new DateTime(nextStep.Year, nextStep.Month, nextStep.Day, nextStep.Hour, 0, 0);
        }

        private void refillPrices(List<RawPriceSpecHourly> rows, List<RawPriceSpecHourly> backupPrices)
        {
            backupPrices = backupPrices.OrderByDescending(c => c.Date).Where(c => c.Avg > 0).ToList();

            Parallel.ForEach(rows, item =>
            {
                if (item.Avg == 0)
                {
                    //this.Log().LogDebug($"Average is zero for Spec: {item.SpecificationId} at {item.Year}/{item.Month}/{item.Day} {item.Hour}");
                    var lastItemHasPrice = backupPrices.Where(c => c.Date < item.Date && c.Avg > 0 && c.SpecificationId == item.SpecificationId).FirstOrDefault();

                    if (lastItemHasPrice != null)
                    {
                        item.Avg = lastItemHasPrice.Avg;
                        //item.Open = lastItemHasPrice.Open;

                        //this.Log().LogDebug($"Override Average for Spec: {item.SpecificationId} at {item.Year}/{item.Month}/{item.Day} {item.Hour} the new price {item.Avg}");
                    }
                }
            });
        }

        private void checkPrice(List<RawPriceSpecHourly> rows)
        {
            int noValueCount = rows.Count(c => c.Avg == 0);
            if (noValueCount > 0)
                this.Log().LogWarning($"CalcHourly - Couldn't fix price for Spec count:{noValueCount} ");

            //foreach (var item in rows)
            //{
            //    if (item.Avg == 0)
            //    {
            //        this.Log().LogWarning($"Couldn't fix price for Spec: {item.SpecificationId} at {item.Year}/{item.Month}/{item.Date} {item.Hour}");
            //    }
            //}
        }
    }
}
