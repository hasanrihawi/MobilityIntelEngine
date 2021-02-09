using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.API.Models
{
    public class ProductWithHealthForReturn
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
        public string BrandName { get; set; }
        public string CategoryName { get; set; }
        public string Ratio { get; set; }
        public List<KeyValuePair<string, int>> HealthDetails { get; set; }
        public int HealthFinalResult
        {
            get
            {
                return HealthDetails.Select(x => x.Value).Min();
            } 
        }
    }
}
