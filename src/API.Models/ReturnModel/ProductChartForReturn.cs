using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.ReturnModel
{
    public class ProductChartForReturn
    {
        public string ReferenceIdId { get; set; }
        public string Name { get; set; }
        public string FullName { get; set; }
        public List<ChartValue> Values { get; set; }
    }

    public class ChartValue
    {
        public DateTime DateTime { get; set; }
        public string AveragePrice { get; set; }
    }
}
