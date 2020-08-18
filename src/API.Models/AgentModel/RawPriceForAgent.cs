using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class RawPriceForAgent
    {
        public int Id { get; set; }

        public int SpecificationId { get; set; }

        public int LinkId { get; set; }

        public double Price { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
