using System;
using System.Collections.Generic;

namespace com.API.Models
{
    public class EditionForReturn
    {
        public Guid ReferenceId { get; set; }

        public string Name { get; set; }

        public double Open { get; set; }

        public double Close { get; set; }

        public double Highest { get; set; }

        public double Lowest { get; set; }

        public double CurrentAverage { get; set; }

        public List<string> GradeAverage { get; set; }

        public double Ratio { get; set; }
        public string BrandName { get; set; }
        public string CategoryName { get; set; }
        public string ProductName { get; set; }
        public bool IsExistInWatchList { get; set; }
        public bool IsExistInWatchChart { get; set; }

        public List<EditionAttributeForReturn> Attributes { get; set; }

    }
}