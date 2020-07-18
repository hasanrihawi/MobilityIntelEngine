using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.ReturnModel
{
    public class ProductOverviewForReturn
    {
        public string ReferenceId { get; set; }
        public double AveragePrice { get; set; }
        public string OpenPrice { get; set; }
        public string ClosePrice { get; set; }
        public string HighestPrice { get; set; }
        public string LowestPrice { get; set; }
        public DateTime DateTime { get; set; }
        public string Name { get; set; }
        public string FullName { get; set; }
        public string Brand { get; set; }
        public string Category { get; set; }
        public string Ratio { get; set; }
    }
}
