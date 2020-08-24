using System;
using System.Collections.Generic;

namespace com.API.Models
{
    public class EditionHourlyForReturn
    {
        public Guid EditionReferenceId { get; set; }

        public string EditionName { get; set; }

        public List<EditionHourlyItem> Values { get; set; }

    }
                                                
    public class EditionHourlyItem
    {
        public DateTime TimeFrame { get; set; }

        public double AveragePrice { get; set; }
    }
}
