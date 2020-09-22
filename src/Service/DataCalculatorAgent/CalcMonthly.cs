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
    public class CalcMonthly
    {
        private readonly IRawPriceSummaryService rawPriceSummaryService;
        private readonly IEditionMonthlyService editionMonthlyService;
        private readonly ISpecificationMonthlyService specificationMonthlyService;
        private List<RawPriceSpecMonthly> rows = new List<RawPriceSpecMonthly>();

        private DateTime specificationStart;
        public CalcMonthly(
                        IRawPriceSummaryService rawPriceSummaryService,
                        IEditionMonthlyService editionMonthlyService,
                        ISpecificationMonthlyService specificationMonthlyService)
        {
            this.rawPriceSummaryService = rawPriceSummaryService;
            this.editionMonthlyService = editionMonthlyService;
            this.specificationMonthlyService = specificationMonthlyService;
        }

        public async Task Run()
        {
            await MonthlySpecificationPrices();
            await MonthlyEditionPrices();


        }

        public async Task MonthlySpecificationPrices()
        {
            specificationStart = getSpecificationFromDate();
            var specificationEnd = getEndDate(specificationStart);

            if (specificationEnd.Month <= specificationStart.Month)
                return;

            rows = await rawPriceSummaryService.RawPriceSummariesByMonths(specificationStart, specificationEnd);

            checkPrice(rows);

            try
            {
                List<SpecificationMonthly> finalResult = new List<SpecificationMonthly>();

                foreach (var item in rows)
                {
                    finalResult.Add(new SpecificationMonthly()
                    {
                        SpecificationId = item.SpecificationId,
                        TimeFrame = new DateTime(item.Year, item.Month, 1, 0, 0, 0),
                        AveragePrice = Math.Round(item.Avg, 2),
                    });
                }

                await specificationMonthlyService.AddRang(finalResult);
            }
            catch (Exception ex)
            {
                this.Log().LogError(ex, "MonthlySpecificationPrices");
            }

            this.Log().LogInformation($"Finish Monthly Specification");
        }

        public async Task MonthlyEditionPrices()
        {
            var editionStart = getEditionFromDate();
            var editionEnd = getEndDate(editionStart);

            if (editionEnd.Subtract(editionStart).TotalHours == 0)
                return;

            if (specificationStart.Subtract(editionStart).TotalHours != 0)
                rows = await rawPriceSummaryService.RawPriceSummariesByMonths(editionStart, editionEnd);

            if (!rows.Any())
                return;

            checkPrice(rows);

            try
            {
                List<EditionMonthly> finalEditionResult = new List<EditionMonthly>();
                var editins = rows.Where(c => c.Avg > 0).GroupBy(c => new { c.EditionId, c.Date });
                foreach (var item in editins)
                {
                    finalEditionResult.Add(new EditionMonthly()
                    {
                        EditionId = item.Key.EditionId,
                        TimeFrame = new DateTime(item.Key.Date.Year, item.Key.Date.Month, 1, 0, 0, 0),
                        AveragePrice = Math.Round(item.Average(c => c.Avg), 2),
                    });
                }

                await editionMonthlyService.AddRang(finalEditionResult);
            }
            catch (Exception ex)
            {
                this.Log().LogError(ex, "MonthlyEditionPrices");
            }

            this.Log().LogInformation($"Finish Monthly Edition");
        }

        private DateTime getSpecificationFromDate()
        {
            DateTime? lastProcess = specificationMonthlyService.GetLastDate();
            if (lastProcess.HasValue)
                return lastProcess.Value;
            else
            {
                var strtPoint = DateTime.UtcNow.CurrentUTC().AddMonths(-2);

                var firstRow = rawPriceSummaryService.GetFirstDate();

                if (firstRow.HasValue)
                    strtPoint = firstRow.Value;

                return new DateTime(strtPoint.Year, strtPoint.Month, 1);
            }

        }

        private DateTime getEditionFromDate()
        {
            DateTime? lastProcess = editionMonthlyService.GetLastDate();
            if (lastProcess.HasValue)
                return lastProcess.Value;
            else
            {
                var strtPoint = DateTime.UtcNow.CurrentUTC().AddMonths(-2);

                var firstRow = rawPriceSummaryService.GetFirstDate();

                if (firstRow.HasValue)
                    strtPoint = firstRow.Value;

                return new DateTime(strtPoint.Year, strtPoint.Month, 1);
            }

        }

        private DateTime getEndDate(DateTime startPoint)
        {
            var date = DateTime.UtcNow.CurrentUTC().CurrentUTC().AddMonths(-1);

            if (date.Subtract(startPoint).TotalDays > 120)
                date = startPoint.AddDays(120);

            return new DateTime(date.Year, date.Month, 1, 0, 0, 0);
        }

        private void checkPrice(List<RawPriceSpecMonthly> rows)
        {
            int noValueCount = rows.Count(c => c.Avg == 0);
            if (noValueCount > 0)
                this.Log().LogWarning($"CalcMonthly - Couldn't fix price for Spec count:{noValueCount} ");

            //foreach (var item in rows)
            //{
            //    if (item.Avg == 0)
            //    {
            //this.Log().LogWarning($"Couldn't fix price for Spec: {item.SpecificationId} at {item.Year}/{item.Month}");
            //    }
            //}
        }
    }
}
