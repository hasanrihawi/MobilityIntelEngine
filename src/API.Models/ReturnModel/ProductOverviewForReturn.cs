using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.ReturnModel
{
    public class ProductOverviewForReturn
    {
        public string Average { get; set; }
        public string Open { get; set; }
        public string Highest { get; set; }
        public string Lowest { get; set; }
        public DateTime DateTime { get; set; }
        public string Name { get; set; }
        public string Brand { get; set; }
        public string Category { get; set; }
        public string Ratio { get; set; }
    }
}
