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
            //if (Debugger.IsAttached)
            //{
            //    return new DateTime(year: 2020,
            //                        month: 9,
            //                        day: 18,

            //                        hour: 19,
            //                        minute: 1,

            //                        second: 0);
            //}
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
    }
}
