using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Microsoft.Extensions.Logging;
using Service.DataAccess.Model;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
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
        private readonly ISpecificationsService specificationsService;
        private readonly IEditionHourlyService editionHourlyService;
        private readonly IEditionsService editionsService;
        private List<RawPriceSpecHourly> rows = new List<RawPriceSpecHourly>();


        private DateTime specificationStart;
        private static MarketForReturn market = null;
        private static int offlineDuration = 0;
        private static int pageSize = 2000;
        public CalcHourly(
                        IRawPriceSummaryService rawPriceSummaryService,
                        IEditionHourlyService editionHourlyService,
                        ISpecificationHourlyService specificationHourlyService,
                        IMarketService marketService,
                        ISpecificationsService specificationsService,
                        IEditionsService editionsService)
        {
            this.rawPriceSummaryService = rawPriceSummaryService;
            this.specificationHourlyService = specificationHourlyService;
            this.marketService = marketService;
            this.specificationsService = specificationsService;
            this.editionHourlyService = editionHourlyService;
            this.editionsService = editionsService;

            if (market == null)
            {
                market = marketService.Find<MarketForReturn>().GetAwaiter().GetResult().Result.First();
                var workingHours = market.CloseAt.Hours - market.OpenAT.Hours;
                offlineDuration = 24 - workingHours;
            }
        }

        public async Task Run()
        {
            var swHourlySpecificationPrices = Stopwatch.StartNew();
            await HourlySpecificationPrices();
            swHourlySpecificationPrices.Stop();
            this.Log().LogInformation($"Stopwatch - HourlySpecificationPrices: {swHourlySpecificationPrices.Elapsed.TotalSeconds}");

            var swHourlyEditionPrices = Stopwatch.StartNew();
            await HourlyEditionPrices();
            swHourlyEditionPrices.Stop();
            this.Log().LogInformation($"Stopwatch - HourlyEditionPrices: {swHourlyEditionPrices.Elapsed.TotalSeconds}");

            var swUpdateSpecificationCurrentPrice = Stopwatch.StartNew();
            await UpdateSpecificationCurrentPrice();
            swUpdateSpecificationCurrentPrice.Stop();
            this.Log().LogInformation($"Stopwatch - UpdateSpecificationCurrentPrice: {swUpdateSpecificationCurrentPrice.Elapsed.TotalSeconds}");

            var swUpdateCurrentPrice = Stopwatch.StartNew();
            await UpdateCurrentPrice();
            swUpdateCurrentPrice.Stop();
            this.Log().LogInformation($"Stopwatch - UpdateCurrentPrice: {swUpdateCurrentPrice.Elapsed.TotalSeconds}");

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

            #region old way to refill
            ///hard refill zero values
            //var oldStart = specificationStart.Subtract(TimeSpan.FromHours(3));

            //if (oldStart.Hour < market.OpenAT.Hours)
            //    oldStart = oldStart.Subtract(TimeSpan.FromHours(16));

            //var priorPrices = await rawPriceSummaryService.RawPriceSummariesByHours(oldStart, specificationStart);
            //priorPrices.AddRange(rows); 
            #endregion
            refillPrices(rows, rows);

            var allSpec = await specificationsService.GetSpecificationHasPrice();
            refillPrices(rows, allSpec.Result);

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

            #region Old way
            ///hard refill zero values
            //var oldStart = editionStart.Subtract(TimeSpan.FromHours(3));

            //if (oldStart.Hour < market.OpenAT.Hours)
            //    oldStart = oldStart.Subtract(TimeSpan.FromHours(16));

            //var priorPrices = await rawPriceSummaryService.RawPriceSummariesByHours(oldStart, editionEnd);
            //priorPrices.AddRange(rows);
            //refillPrices(rows, priorPrices); 
            #endregion

            refillPrices(rows, rows);
            var allSpec = await specificationsService.GetSpecificationHasPrice();
            refillPrices(rows, allSpec.Result);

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

        public async Task UpdateSpecificationCurrentPrice()
        {
            if (!rows.Any())
                return;

            var lastRecordOfDate = rows.OrderByDescending(c => c.Date).First().Date;

            var LastDateSpecifications = rows.Where(c => c.Avg > 0 && c.Date == lastRecordOfDate)
                              .GroupBy(c => new { c.SpecificationId, c.Date });

            var buffer = new List<Specification>();
            Parallel.ForEach(LastDateSpecifications.Where(c => c.Average(c => c.Avg) > 0), item =>
            //foreach (var item in LastDateSpecifications.Where(c => c.Average(c => c.Avg) > 0))
            {
                try
                {
                    Specification entity = new Specification();
                    entity.Id = item.Key.SpecificationId;

                    entity.CurrentAverage = Math.Round(item.Average(c => c.Avg), 2);
                    entity.Close = entity.CurrentAverage;

                    if (rows.Any(c => c.SpecificationId == item.Key.SpecificationId && c.Date == lastRecordOfDate))
                        entity.Highest = Math.Round(rows.Where(c => c.SpecificationId == item.Key.SpecificationId && c.Date == lastRecordOfDate).Average(c => c.Max), 2);


                    if (rows.Any(c => c.SpecificationId == item.Key.SpecificationId && c.Date == lastRecordOfDate && c.Min > 0))
                        entity.Lowest = Math.Round(rows.Where(c => c.SpecificationId == item.Key.SpecificationId && c.Date == lastRecordOfDate && c.Min > 0).Average(c => c.Min), 2);

                    if (rows.Any(c => c.SpecificationId == item.Key.SpecificationId && c.Date == lastRecordOfDate && c.Open > 0))
                        entity.Open = Math.Round(rows.Where(c => c.SpecificationId == item.Key.SpecificationId && c.Date == lastRecordOfDate && c.Open > 0).Average(c => c.Open), 2);

                    entity.CalcRatio();

                    buffer.Add(entity);
                }
                catch (Exception ex)
                {
                    this.Log().LogError(ex, $"UpdateCurrentPrice - Specification {item.Key.SpecificationId}");
                }
            });

            try
            {
                for (int pageIndex = 0; pageIndex <= buffer.Count / pageSize; pageIndex++)
                {
                    var page = buffer.Take(pageSize).Skip(pageSize * pageIndex);
                    if (page.Count() == 0)
                        break;

                    await specificationsService.UpdatePrice(page.ToList());
                }
            }
            catch (Exception ex)
            {
                this.Log().LogError(ex, $"UpdateCurrentPrice - Specification save last batch");
            }

            this.Log().LogInformation($"Finish Update Specification CurrentPrice");
        }

        public async Task UpdateCurrentPrice()
        {
            if (!rows.Any())
                return;

            var lastRecordOfDate = rows.OrderByDescending(c => c.Date).First().Date;

            var LastDateEditions = rows.Where(c => c.Avg > 0 && c.Date == lastRecordOfDate)
                              .GroupBy(c => new { c.EditionId, c.Date });

            var buffer = new ConcurrentBag<Edition>();

            Parallel.ForEach(LastDateEditions.Where(c => c.Average(c => c.Avg) > 0), item =>
            //foreach (var item in LastDateEditions.Where(c => c.Average(c => c.Avg) > 0))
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

                    buffer.Add(entity);

                }
                catch (Exception ex)
                {
                    this.Log().LogError(ex, $"UpdateCurrentPrice - Edition {item.Key.EditionId}");
                }
            });

            try
            {


                for (int pageIndex = 0; pageIndex <= buffer.Count / pageSize; pageIndex++)
                {
                    var page = buffer.Take(pageSize).Skip(pageSize * pageIndex);
                    if (page.Count() == 0)
                        break;
                    await editionsService.UpdatePrice(page.ToList());
                }
            }
            catch (Exception ex)
            {
                this.Log().LogError(ex, $"UpdateCurrentPrice - Edition save last batch");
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

            //if (currentDate.Subtract(startPoint).TotalHours <= 1)
            //    return new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, currentDate.Hour, 0, 0);
            //else
            //{
            //    /// during working hours (add 1 hour)
            //    if (startPoint.Hour < market.CloseAt.Hours)
            //    {
            //        currentDate = startPoint.AddHours(1);
            //    }
            //    else if (startPoint.Hour == market.CloseAt.Hours)
            //    {
            //        currentDate = startPoint.AddHours(offlineDuration);
            //    }

            //    return new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, currentDate.Hour, 0, 0);
            //}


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

        private void refillPrices(List<RawPriceSpecHourly> rows, List<Specification> specifications)
        {
            Parallel.ForEach(rows.Where(a => a.Avg == 0), item =>
              {
                  var spec = specifications.Where(c => c.Id == item.SpecificationId).FirstOrDefault();
                  if (spec != null)
                  {
                      item.Avg = spec.CurrentAverage;
                  }
              });
        }

        private void checkPrice(List<RawPriceSpecHourly> rows)
        {
            int noValueCount = rows.Count(c => c.Avg == 0);

            if (noValueCount > 0)
                this.Log().LogWarning($"CalcHourly - Couldn't fix price for Spec count:{noValueCount}, Edition  count:{rows.Where(c => c.Avg == 0).Select(d => d.EditionId).Distinct().Count()} ");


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
