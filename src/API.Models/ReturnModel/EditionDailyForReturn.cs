using System;
using System.Collections.Generic;

namespace com.API.Models
{
    public class EditionDailyForReturn
    {
        public Guid EditionReferenceId { get; set; }

        public string EditionName { get; set; }

        public List<EditionDailyItem> Values { get; set; }

    }

    public class EditionDailyItem
    {
        public double Open { get; set; }

        public double Close { get; set; }

        public double Highest { get; set; }

        public double Lowest { get; set; }

        public double Ratio { get; set; }

        public DateTime TimeFrame { get; set; }

        public double AveragePrice { get; set; }
    }
}