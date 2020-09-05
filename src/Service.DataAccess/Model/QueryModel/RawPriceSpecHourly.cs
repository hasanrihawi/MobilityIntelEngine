using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class RawPriceSpecHourly
    {
        public long SpecificationId { get; set; }

        public int EditionId { get; set; }

        public int Year { get; set; }

        public int Month { get; set; }

        public int Day { get; set; }

        public int Hour { get; set; }

        public double Avg { get; set; }

        public double Open { get; set; }

        public double Min { get; set; }

        public double Max { get; set; }

        public DateTime Date { get { return new DateTime(Year, Month, Day, Hour, 0, 0); } }

        public double CalcRatio()
        {
            double ratio = ((Avg - Open) / Open) * 100;
            return double.IsInfinity(ratio) || double.IsNaN(ratio) ? 0 : Math.Round(ratio, 2);
        }

        public override string ToString()
        {
            return $"{SpecificationId} {Year}-{Month}-{Day} {Hour} : {Avg}";
        }
    }
}
