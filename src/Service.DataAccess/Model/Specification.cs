using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class Specification : BaseEntity
    {
        public long EditionId { get; set; }
        public Edition Edition { get; set; }
        public string Name { get; set; }

        public double Open { get; set; }
        public double Close { get; set; }
        public double Highest { get; set; }
        public double Lowest { get; set; }
        public double CurrentAverage { get; set; }
        public double Ratio { get; set; }
        public bool IsActive { get; set; } = false;

        public List<SpecificationAttribute> Attributes { get; set; }

    }
}
