using System;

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

        public double Ratio { get; set; }

    }
}