using System;

namespace com.API.Models.ReturnModel
{
    public class EditionHourlyForReturn
    {
        public int EditionId { get; set; }

        public string EditionName { get; set; }

        public DateTime TimeFrame { get; set; }

        public double AveragePrice { get; set; }

    }
}
