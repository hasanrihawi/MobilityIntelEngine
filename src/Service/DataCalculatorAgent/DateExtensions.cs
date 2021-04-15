using com.API.Models;
using com.Shared.Core.Consts;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace com.Service.DataCalculatorAgent
{
    public static class DateExtensions
    {
        private static DateTime currentUTC;
        public static DateTime CurrentUTC(this DateTime date)
        {
            if (Environment.GetEnvironmentVariable(EnvironmentVariableConsts.ASPNETCORE_ENVIRONMENT) == EnvironmentVariableConsts.Testing)
            {
                return currentUTC;
            }
            else
            {
                return DateTime.UtcNow;
            }
        }

        public static void SetCurrent(this DateTime date)
        {
            currentUTC = date;
        }

        public static DateTime GetNextActiveHour(this DateTime date, MarketForReturn market)
        {
            if (Environment.GetEnvironmentVariable(EnvironmentVariableConsts.ASPNETCORE_ENVIRONMENT) == EnvironmentVariableConsts.Testing)
            {
                return date.AddDays(1);
            }
            else
            {
                var nextHour = date.AddHours(1);

                if (nextHour.Hour >= market.OpenAT.Hours && nextHour.Hour <= market.CloseAt.Hours)
                    return nextHour;
                else
                {
                    return GetNextActiveHour(nextHour, market);
                }
            }
        }
    }
}
