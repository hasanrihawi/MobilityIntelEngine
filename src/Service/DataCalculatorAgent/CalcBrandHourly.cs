using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Microsoft.Extensions.Logging;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace com.Service.DataCalculatorAgent
{
    public class CalcBrandHourly
    {
        private readonly IRawPriceSummaryService rawPriceSummaryService;
        private readonly IBrandsHourlyService brandsDailyService;
        private List<RawPriceBrandHourly> rows = new List<RawPriceBrandHourly>();

        public CalcBrandHourly(IRawPriceSummaryService rawPriceSummaryService,
                               IBrandsHourlyService brandsDailyService)
        {
            this.rawPriceSummaryService = rawPriceSummaryService;
            this.brandsDailyService = brandsDailyService;
        }

        public async Task Run()
        {
            await HourlyBrand();
        }

        public async Task HourlyBrand()
        {
            var start = getBrandFromDate();
            var end = getEndDate();

            if (end.Subtract(start).TotalHours == 0)
                return;

            rows = await rawPriceSummaryService.RawPriceBrandByHours(start, end);

            if (!rows.Any())
                return;


            ///hard refill zero values
            var priorPrices = await rawPriceSummaryService.RawPriceBrandByHours(start.AddDays(-1), end);
            refillPrices(rows, priorPrices);

            checkPrice(rows);

            try
            {
                List<BrandHourly> finalSpecResult = new List<BrandHourly>();

                foreach (var item in rows)
                {
                    finalSpecResult.Add(new BrandHourly()
                    {
                        BrandId = item.BrandId,
                        TimeFrame = new DateTime(item.Year, item.Month, item.Day, item.Hour, 0, 0),
                        Ratio = calcRetio(item),
                    });
                }

                await brandsDailyService.AddRang(finalSpecResult);
            }
            catch (Exception ex)
            {
                this.Log().LogError(ex, "HourlySpecificationPrices");
            }
        }

        private double calcRetio(RawPriceBrandHourly item)
        {
            /////get first price at for the smae day for the brand
            //var Open = rows.Where(c => c.BrandId == item.BrandId 
            //                        && c.Year == item.Year 
            //                        && c.Month == item.Month 
            //                        && c.Day == item.Day)
            //                        .OrderBy(c => c.Date)
            //                        .FirstOrDefault().Avg;
            


            double ratio = ((item.Avg - item.Open) / item.Open) * 100;
            return double.IsInfinity(ratio) || double.IsNaN(ratio) ? 0 : Math.Round(ratio, 2);

        }

        private DateTime getBrandFromDate()
        {
            DateTime? lastProcess = brandsDailyService.GetLastDate();
            if (lastProcess.HasValue)
                return lastProcess.Value;
            else
            {
                var date = DateTime.UtcNow.CurrentUTC().AddDays(-2);
                return new DateTime(date.Year, date.Month, date.Day, date.Hour, 0, 0);
            }
        }

        private DateTime getEndDate()
        {
            var date = DateTime.UtcNow.CurrentUTC().AddHours(-1);
            return new DateTime(date.Year, date.Month, date.Day, date.Hour, 0, 0);
        }

        private void refillPrices(List<RawPriceBrandHourly> rows, List<RawPriceBrandHourly> backupPrices)
        {
            foreach (var item in rows)
            {
                if (item.Avg == 0)
                {
                    this.Log().LogDebug($"Average Brand is zero for Brand: {item.BrandId} at {item.Year}/{item.Month}/{item.Day} {item.Hour}");
                    var lastItemHasPrice = backupPrices.Where(c => c.Date < item.Date && c.Avg > 0 && c.BrandId == item.BrandId).OrderByDescending(c => c.Date).FirstOrDefault();

                    if (lastItemHasPrice != null)
                    {
                        item.Avg = lastItemHasPrice.Avg;

                        this.Log().LogDebug($"Brand Override Average for Spec: {item.BrandId} at {item.Year}/{item.Month}/{item.Day} {item.Hour} the new price {item.Avg}");
                    }
                }
            }
        }

        private void checkPrice(List<RawPriceBrandHourly> rows)
        {
            int noValueCount = rows.Count(c => c.Avg == 0);

            if (noValueCount > 0)
                this.Log().LogWarning($"BrandHourly - Couldn't fix price for Spec count:{noValueCount} ");
            //foreach (var item in rows)
            //{
            //    if (item.Avg == 0)
            //    {
            //        this.Log().LogWarning($"Couldn't fix price for Brand: {item.BrandId} at {item.Year}/{item.Month}/{item.Date} {item.Hour}");
            //    }
            //}
        }
    }
}
