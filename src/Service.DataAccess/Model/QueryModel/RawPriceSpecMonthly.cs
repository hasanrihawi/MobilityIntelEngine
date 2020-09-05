using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class RawPriceSpecMonthly
    {
        public long SpecificationId { get; set; }

        public long EditionId { get; set; }

        public int Year { get; set; }

        public int Month { get; set; }

        public double Avg { get; set; }

     
        public DateTime Date { get { return new DateTime(Year, Month, 1, 0, 0, 0); } }


        public override string ToString()
        {
            return $"{SpecificationId} {Year}-{Month} : {Avg}";
        }
    }
}
