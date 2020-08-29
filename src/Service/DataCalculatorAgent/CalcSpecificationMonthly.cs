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
    public class CalcSpecificationMonthly
    {
        private readonly IRawPriceSummaryService rawPriceSummaryService;
        private readonly ISpecificationMonthlyService specificationMonthlyService;

        public CalcSpecificationMonthly(
                        IRawPriceSummaryService rawPriceSummaryService,
                        ISpecificationMonthlyService specificationMonthlyService)
        {
            this.rawPriceSummaryService = rawPriceSummaryService;
            this.specificationMonthlyService = specificationMonthlyService;
        }

        public async Task Run()
        {
            await MonthlyPrices();
        }

        public async Task MonthlyPrices()
        {
            var from = getFromDate();
            var end = DateTime.UtcNow.AddMonths(-1);

            if (end.Month <= from.Month)
                return;

            var rows = await rawPriceSummaryService.RawPriceSummariesByMonths(from, end);

            checkPrice(rows);

            List<SpecificationMonthly> finalResult = new List<SpecificationMonthly>();

            foreach (var item in rows)
            {
                finalResult.Add(new SpecificationMonthly()
                {
                    SpecificationId = item.SpecificationId,
                    TimeFrame = new DateTime(item.Year, item.Month, 1, 0, 0, 0),
                    AveragePrice = item.Avg,
                });
            }

            await specificationMonthlyService.AddRang(finalResult);
        }

        private DateTime getFromDate()
        {
            DateTime? lastProcess = specificationMonthlyService.GetLastDate();
            if (lastProcess.HasValue)
                return lastProcess.Value;
            else
            {
                var strtPoint = DateTime.UtcNow.AddMonths(-2);
                return new DateTime(strtPoint.Year, strtPoint.Month, 1);
            }

        }

        private void checkPrice(List<RawPriceSpecMonthly> rows)
        {
            foreach (var item in rows)
            {
                if (item.Avg == 0)
                {
                    this.Log().LogError($"Couldn't fix price for Spec: {item.SpecificationId} at {item.Year}/{item.Month}");
                }
            }
        }
    }
}
