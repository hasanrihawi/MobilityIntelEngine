using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class RawPriceSummary
    {
        public int SpecificationId { get; set; }

        public int Year { get; set; }

        public int Month { get; set; }

        public int Day { get; set; }

        public int Hour { get; set; }

        public decimal Avg { get; set; }
    }
}
