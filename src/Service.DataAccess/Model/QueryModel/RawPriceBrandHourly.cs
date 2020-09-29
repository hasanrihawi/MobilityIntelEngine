using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class RawPriceBrandHourly
    {
        public long BrandId { get; set; }

        public int Year { get; set; }

        public int Month { get; set; }

        public int Day { get; set; }

        public int Hour { get; set; }

        public double Avg { get; set; }

        public double Open { get; set; }

        public DateTime Date { get { return new DateTime(Year, Month, Day, Hour, 0, 0); } }

        
        public override string ToString()
        {
            return $"{BrandId} {Year}-{Month}-{Day} {Hour} : {Avg}";
        }
    }
}
