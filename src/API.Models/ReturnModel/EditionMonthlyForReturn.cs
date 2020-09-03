using System;
using System.Collections.Generic;

namespace com.API.Models
{
    public class EditionMonthlyForReturn
    {
        public Guid EditionReferenceId { get; set; }

        public string EditionName { get; set; }

        public List<EditionMonthlyItem> Values { get; set; }

    }
                                                
    public class EditionMonthlyItem
    {
        public DateTime TimeFrame { get; set; }

        public double AveragePrice { get; set; }
    }
}
