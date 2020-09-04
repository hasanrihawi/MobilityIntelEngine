using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class SpecificationDaily : BaseEntity
    {
        public long SpecificationId { get; set; }

        public Specification Specification { get; set; }

        public double AveragePrice { get; set; }

        public double Open { get; set; }

        public double Close { get; set; }

        public double Highest { get; set; }

        public double Lowest { get; set; }

        public double Ratio { get; set; }

        public DateTime TimeFrame { get; set; }
    }
}
