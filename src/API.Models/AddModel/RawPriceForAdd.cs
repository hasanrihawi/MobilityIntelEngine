using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class RawPriceForAdd
    {
        public int SpecificationId { get; set; }

        public int LinkId { get; set; }

        public double Price { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
