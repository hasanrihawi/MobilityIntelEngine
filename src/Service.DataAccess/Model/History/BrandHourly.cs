using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class BrandHourly : BaseEntity
    {
        public long BrandId { get; set; }

        public Brand Brand { get; set; }

        public DateTime TimeFrame { get; set; }

        public double Ratio { get; set; }
    }
}
