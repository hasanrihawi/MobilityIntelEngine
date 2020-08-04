using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class BrandDaily : BaseEntity
    {
        public int BrandId { get; set; }

        public Brand Brand { get; set; }

        public DateTime TimeFrame { get; set; }

        public double Ratio { get; set; }
    }
}
