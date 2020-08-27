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
    public class SpecificationCalculator
    {
        private readonly IRawPriceSummaryService rawPriceSummaryService;
        private readonly ISpecificationHourlyService specificationHourlyService;

        public SpecificationCalculator(IRawPriceSummaryService rawPriceSummaryService, ISpecificationHourlyService specificationHourlyService)
        {
            this.rawPriceSummaryService = rawPriceSummaryService;
            this.specificationHourlyService = specificationHourlyService;
        }


        public async Task Process()
        {
            await HourlyPrices();


        }

        private async Task HourlyPrices()
        {
            var from = new DateTime(2020, 8, 18, 0, 0, 0);
            var end = new DateTime(2020, 8, 23, 23, 0, 0);

            ///soft refill zero values
            var rows = await rawPriceSummaryService.RawPriceSummariesByHours(from, end);
            refillPrices(rows, rows);

            ///hard refill zero values
            var oldPrices = await rawPriceSummaryService.RawPriceSummariesByHours(from.AddDays(-1), from);
            refillPrices(rows, oldPrices);

            checkPrice(rows);

            List<SpecificationHourly> finalResult = new List<SpecificationHourly>();

            foreach (var item in rows)
            {
                finalResult.Add(new SpecificationHourly()
                {
                    SpecificationId = item.SpecificationId,
                    TimeFrame = new DateTime(item.Year, item.Month, item.Day, item.Hour, 0, 0),
                    AveragePrice = item.Avg,
                });
            }

            await specificationHourlyService.AddRang(finalResult);
        }

        private void refillPrices(List<RawPriceSummary> rows, List<RawPriceSummary> backupPrices)
        {
            foreach (var item in rows)
            {
                if (item.Avg == 0)
                {
                    this.Log().LogDebug($"Average is zero for Spec: {item.SpecificationId} at {item.Year}/{item.Month}/{item.Date} {item.Hour}");
                    var lastItemHasPrice = backupPrices.Where(c => c.Date < item.Date && c.Avg > 0 && c.SpecificationId == item.SpecificationId).OrderByDescending(c => c.Date).FirstOrDefault();

                    if (lastItemHasPrice != null)
                    {
                        item.Avg = lastItemHasPrice.Avg;
                        this.Log().LogDebug($"Override Average for Spec: {item.SpecificationId} at {item.Year}/{item.Month}/{item.Date} {item.Hour}   the new price {item.Avg}");
                    }
                }
            }
        }

        private void checkPrice(List<RawPriceSummary> rows)
        {
            foreach (var item in rows)
            {
                if (item.Avg == 0)
                {
                    this.Log().LogError($"Couldn't fix price for Spec: {item.SpecificationId} at {item.Year}/{item.Month}/{item.Date} {item.Hour}");
                }
            }
        }
    }
}
