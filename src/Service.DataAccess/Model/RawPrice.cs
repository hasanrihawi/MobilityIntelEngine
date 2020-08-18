using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class RawPrice : BaseEntity
    {
        public int Id { get; set; }

        public int SpecificationId { get; set; }

        public Specification Specification { get; set; }

        public int LinkId { get; set; }

        public Link Link { get; set; }

        public double Price { get; set; }

    }
}
