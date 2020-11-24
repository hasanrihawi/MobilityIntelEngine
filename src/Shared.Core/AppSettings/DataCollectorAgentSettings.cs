using System;
using System.Collections.Generic;
using System.Text;

namespace com.Shared.Core.AppSettings
{
    public class DataCollectorAgentSettings
    {
        public int Page { get; set; }

        public int TimeOutByMinutes { get; set; }

        public int MaxErrorsByProvider { get; set; }

        public int SchedulerByMinutes { get; set; }

        public double PriceNotFoundIterationFactor { get; set; }

        public double PageNotFoundIterationFactor { get; set; }

        public double UnexpectedErrorIterationFactor { get; set; }
    }
}
