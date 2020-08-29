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
    public class CalcSpecificationHourly
    {
        private readonly IRawPriceSummaryService rawPriceSummaryService;
        private readonly ISpecificationHourlyService specificationHourlyService;

        public CalcSpecificationHourly(
                        IRawPriceSummaryService rawPriceSummaryService,
                        ISpecificationHourlyService specificationHourlyService)
        {
            this.rawPriceSummaryService = rawPriceSummaryService;
            this.specificationHourlyService = specificationHourlyService;
        }

        public async Task Run()
        {
            await HourlyPrices();
        }

        public async Task HourlyPrices()
        {
            var from = getFromDate();
            var end = getEndDate();

            if (end.Subtract(from).Hours == 0)
                return;

            var rows = await rawPriceSummaryService.RawPriceSummariesByHours(from, end);

            if (!rows.Any())
                return;


            ///hard refill zero values
            var priorPrices = await rawPriceSummaryService.RawPriceSummariesByHours(from.AddDays(-1), end);
            refillPrices(rows, priorPrices);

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

        private DateTime getFromDate()
        {
            DateTime? lastProcess = specificationHourlyService.GetLastDate();
            if (lastProcess.HasValue)
                return lastProcess.Value;
            else
            {
                var date = DateTime.UtcNow.AddDays(-3);
                return new DateTime(date.Year, date.Month, date.Day, date.Hour, 0, 0);
            }
        }

        private DateTime getEndDate()
        {
            var date = DateTime.UtcNow.AddHours(-1);
            return new DateTime(date.Year, date.Month, date.Day, date.Hour, 0, 0);
        }

        private void refillPrices(List<RawPriceSpecHourly> rows, List<RawPriceSpecHourly> backupPrices)
        {
            foreach (var item in rows)
            {
                if (item.Avg == 0)
                {
                    this.Log().LogDebug($"Average is zero for Spec: {item.SpecificationId} at {item.Year}/{item.Month}/{item.Day} {item.Hour}");
                    var lastItemHasPrice = backupPrices.Where(c => c.Date < item.Date && c.Avg > 0 && c.SpecificationId == item.SpecificationId).OrderByDescending(c => c.Date).FirstOrDefault();

                    if (lastItemHasPrice != null)
                    {
                        item.Avg = lastItemHasPrice.Avg;
                        this.Log().LogDebug($"Override Average for Spec: {item.SpecificationId} at {item.Year}/{item.Month}/{item.Day} {item.Hour} the new price {item.Avg}");
                    }
                }
            }
        }

        private void checkPrice(List<RawPriceSpecHourly> rows)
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
