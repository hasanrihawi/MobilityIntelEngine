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
    public class CalcSpecificationDaily
    {
        private readonly IRawPriceSummaryService rawPriceSummaryService;
        private readonly ISpecificationDailyService specificationDailyService;

        public CalcSpecificationDaily(
                        IRawPriceSummaryService rawPriceSummaryService,
                        ISpecificationDailyService specificationDailyService)
        {
            this.rawPriceSummaryService = rawPriceSummaryService;
            this.specificationDailyService = specificationDailyService;
        }

        public async Task Run()
        {
            await DailyPrices();
        }

        public async Task DailyPrices()
        {
            var from = getFromDate();
            var end = DateTime.UtcNow.AddDays(-1);

            if (end.Subtract(from).Days == 0)
                return;

            var rows = await rawPriceSummaryService.RawPriceSummariesByDays(from, end);

            ///hard refill zero values
            var priorPrices = await rawPriceSummaryService.RawPriceSummariesByDays(from.AddDays(-2), end);
            refillPrices(rows, priorPrices);

            checkPrice(rows);

            List<SpecificationDaily> finalResult = new List<SpecificationDaily>();

            foreach (var item in rows)
            {
                finalResult.Add(new SpecificationDaily()
                {
                    SpecificationId = item.SpecificationId,
                    TimeFrame = new DateTime(item.Year, item.Month, item.Day, 0, 0, 0),
                    AveragePrice = item.Avg,
                    Lowest = item.Min,
                    Highest = item.Max,
                    Open = item.Open,
                    Close = item.Close,
                    Ratio = item.CalcRatio()
                });
            }

            await specificationDailyService.AddRang(finalResult);
        }

        private DateTime getFromDate()
        {
            DateTime? lastProcess = specificationDailyService.GetLastDate();
            if (lastProcess.HasValue)
                return lastProcess.Value;
            else
            {
                var strtPoint = DateTime.UtcNow.AddDays(-3);
                return new DateTime(strtPoint.Year, strtPoint.Month, strtPoint.Day);
            }

        }
        private void refillPrices(List<RawPriceSpecDaily> rows, List<RawPriceSpecDaily> backupPrices)
        {
            foreach (var item in rows)
            {
                if (item.Avg == 0)
                {
                    this.Log().LogDebug($"Average is zero for Spec: {item.SpecificationId} at {item.Year}/{item.Month}/{item.Day}");
                    var lastItemHasPrice = backupPrices.Where(c => c.Date < item.Date && c.Avg > 0 && c.SpecificationId == item.SpecificationId).OrderByDescending(c => c.Date).FirstOrDefault();

                    if (lastItemHasPrice != null)
                    {
                        item.Avg = lastItemHasPrice.Avg;
                        this.Log().LogDebug($"Override Average for Spec: {item.SpecificationId} at {item.Year}/{item.Month}/{item.Day} the new price {item.Avg}");
                    }
                }
            }
        }

        private void checkPrice(List<RawPriceSpecDaily> rows)
        {
            foreach (var item in rows)
            {
                if (item.Avg == 0)
                {
                    this.Log().LogError($"Couldn't fix price for Spec: {item.SpecificationId} at {item.Year}/{item.Month}/{item.Date}");
                }
            }
        }
    }
}
