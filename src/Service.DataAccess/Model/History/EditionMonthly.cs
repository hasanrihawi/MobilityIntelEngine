using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class EditionMonthly : BaseEntity
    {
        public long EditionId { get; set; }

        public Edition Edition { get; set; }

        public double AveragePrice { get; set; }

        public DateTime TimeFrame { get; set; }
    }
}
