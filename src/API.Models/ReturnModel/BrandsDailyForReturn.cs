using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class BrandsDailyForReturn
    {
        public Guid BrandReferenceId { get; set; }

        public string BrandName { get; set; }

        //public DateTime TimeFrame { get; set; }

        public double Ratio { get; set; }
    }
}
