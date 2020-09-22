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
    public class CalcDaily
    {
        private readonly IRawPriceSummaryService rawPriceSummaryService;
        private readonly IEditionDailyService editionDailyService;
        private readonly ISpecificationDailyService specificationDailyService;

        private List<RawPriceSpecDaily> rows = new List<RawPriceSpecDaily>();


        private DateTime specificationStart;

        public CalcDaily(
                        IRawPriceSummaryService rawPriceSummaryService,
                        IEditionDailyService editionDailyService,
                        ISpecificationDailyService specificationDailyService)
        {
            this.rawPriceSummaryService = rawPriceSummaryService;
            this.editionDailyService = editionDailyService;
            this.specificationDailyService = specificationDailyService;
        }

        public async Task Run()
        {
            await DailySpecificationPrices();
            await DailyEditionPrices();
        }

        public async Task DailySpecificationPrices()
        {
            specificationStart = getSpecificationFromDate();
            var end = getEndDate(specificationStart);

            if (end.Subtract(specificationStart).TotalDays <= 0)
                return;

            rows = await rawPriceSummaryService.RawPriceSummariesByDays(specificationStart, end);

            ///hard refill zero values
            var priorPrices = await rawPriceSummaryService.RawPriceSummariesByDays(specificationStart.AddDays(-2), end);
            refillPrices(rows, priorPrices);

            checkPrice(rows);

            List<SpecificationDaily> finalResult = new List<SpecificationDaily>();

            try
            {
                foreach (var item in rows)
                {
                    finalResult.Add(new SpecificationDaily()
                    {
                        SpecificationId = item.SpecificationId,
                        TimeFrame = new DateTime(item.Year, item.Month, item.Day, 0, 0, 0),
                        AveragePrice = Math.Round(item.Avg, 2),
                        Lowest = Math.Round(item.Min, 2),
                        Highest = Math.Round(item.Max, 2),
                        Open = Math.Round(item.Open, 2),
                        Close = Math.Round(item.Close, 2),
                        Ratio = Math.Round(item.CalcRatio(), 2)
                    });
                }

                await specificationDailyService.AddRang(finalResult);
            }
            catch (Exception ex)
            {
                this.Log().LogError(ex, "DailySpecificationPrices");
            }

            this.Log().LogInformation($"Finish Daily Specification");
        }

        public async Task DailyEditionPrices()
        {
            var editionStart = getEditionFromDate();
            var editionEnd = getEndDate(editionStart);

            if (editionEnd.Subtract(editionStart).Days == 0)
                return;

            if (specificationStart.Subtract(editionStart).TotalHours != 0)
                rows = await rawPriceSummaryService.RawPriceSummariesByDays(editionStart, editionEnd);

            if (!rows.Any())
                return;

            ///hard refill zero values
            var priorPrices = await rawPriceSummaryService.RawPriceSummariesByDays(editionStart.AddDays(-2), editionEnd);
            refillPrices(rows, priorPrices);

            checkPrice(rows);


            try
            {
                List<EditionDaily> finalEditionResult = new List<EditionDaily>();
                var editins = rows.Where(c => c.Avg > 0).GroupBy(c => new { c.EditionId, c.Date });
                foreach (var item in editins)
                {
                    finalEditionResult.Add(new EditionDaily()
                    {
                        EditionId = item.Key.EditionId,
                        TimeFrame = new DateTime(item.Key.Date.Year, item.Key.Date.Month, item.Key.Date.Day, item.Key.Date.Hour, 0, 0),
                        AveragePrice = Math.Round(item.Average(c => c.Avg), 0),
                        Lowest = Math.Round(item.Average(c => c.Min), 0),
                        Highest = Math.Round(item.Average(c => c.Max), 0),
                        Open = Math.Round(item.Average(c => c.Open), 0),
                        Close = Math.Round(item.Average(c => c.Close), 0),
                        Ratio = Math.Round(item.Average(c => c.CalcRatio()), 0),
                    });
                }

                await editionDailyService.AddRang(finalEditionResult);
            }
            catch (Exception ex)
            {
                this.Log().LogError(ex, "DailyEditionPrices");
            }

            this.Log().LogInformation($"Finish Daily Edition");
        }

        private DateTime getSpecificationFromDate()
        {
            DateTime? lastProcess = specificationDailyService.GetLastDate();
            if (lastProcess.HasValue)
                return lastProcess.Value;
            else
            {
                var strtPoint = DateTime.UtcNow.CurrentUTC().AddDays(-3);

                var firstRow = rawPriceSummaryService.GetFirstDate();

                if (firstRow.HasValue)
                    strtPoint = firstRow.Value;

                return new DateTime(strtPoint.Year, strtPoint.Month, strtPoint.Day);
            }

        }

        private DateTime getEditionFromDate()
        {
            DateTime? lastProcess = editionDailyService.GetLastDate();
            if (lastProcess.HasValue)
                return lastProcess.Value;
            else
            {
                var strtPoint = DateTime.UtcNow.CurrentUTC().AddDays(-3);

                var firstRow = rawPriceSummaryService.GetFirstDate();

                if (firstRow.HasValue)
                    strtPoint = firstRow.Value;

                return new DateTime(strtPoint.Year, strtPoint.Month, strtPoint.Day);
            }
        }

        private DateTime getEndDate(DateTime startPoint)
        {
            var currentDate = DateTime.UtcNow.CurrentUTC().AddDays(-1);

            if (currentDate.Subtract(startPoint).TotalDays > 3)
                currentDate = startPoint.AddDays(3);

            return new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, 0, 0, 0);
        }

        private void refillPrices(List<RawPriceSpecDaily> rows, List<RawPriceSpecDaily> backupPrices)
        {
            foreach (var item in rows)
            {
                if (item.Avg == 0)
                {
                    //this.Log().LogDebug($"Average is zero for Spec: {item.SpecificationId} at {item.Year}/{item.Month}/{item.Day}");
                    var lastItemHasPrice = backupPrices.Where(c => c.Date < item.Date && c.Avg > 0 && c.SpecificationId == item.SpecificationId).OrderByDescending(c => c.Date).FirstOrDefault();

                    if (lastItemHasPrice != null)
                    {
                        item.Avg = lastItemHasPrice.Avg;
                        //this.Log().LogDebug($"Override Average for Spec: {item.SpecificationId} at {item.Year}/{item.Month}/{item.Day} the new price {item.Avg}");
                    }
                }
            }
        }

        private void checkPrice(List<RawPriceSpecDaily> rows)
        {
            int noValueCount = rows.Count(c => c.Avg == 0);
            if (noValueCount > 0)
                this.Log().LogWarning($"CalcDaily - Couldn't fix price for Spec count:{noValueCount} ");

            //foreach (var item in rows)
            //{
            //    if (item.Avg == 0)
            //    {
            //        this.Log().LogWarning($"Couldn't fix price for Spec: {item.SpecificationId} at {item.Year}/{item.Month}/{item.Date}");
            //    }
            //}
        }
    }
}
