using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class SpecificationMonthly : BaseEntity
    {
        public long SpecificationId { get; set; }
        public Specification Specification { get; set; }
        public double AveragePrice { get; set; }
        public DateTime TimeFrame { get; set; }
    }
}
