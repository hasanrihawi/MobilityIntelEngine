using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace com.Service.DataCalculatorAgent
{
    public static class DateExtensions
    {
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
            //else
            {
                return DateTime.UtcNow;
            }
        }
    }
}
