using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class RawPrice : BaseEntity
    {

        public long SpecificationId { get; set; }

        public Specification Specification { get; set; }

        public long LinkId { get; set; }

        public Link Link { get; set; }

        public double Price { get; set; }

    }
}
