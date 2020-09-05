using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class RawPriceSpecDaily
    {
        public long SpecificationId { get; set; }

        public long EditionId { get; set; }

        public int Year { get; set; }

        public int Month { get; set; }

        public int Day { get; set; }

        public double Avg { get; set; }

        public double Open { get; set; }

        public double Close { get; set; }

        public double Max { get; set; }

        public double Min { get; set; }

        public DateTime Date { get { return new DateTime(Year, Month, Day, 0, 0, 0); } }

        public double CalcRatio()
        {
            double ratio = ((Close - Open) / Open) * 100;
            return double.IsInfinity(ratio) || double.IsNaN(ratio) ? 0 : Math.Round(ratio, 2);
        }


        public override string ToString()
        {
            return $"{SpecificationId} {Year}-{Month}-{Day} : {Avg}";
        }
    }
}
