using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class BrandDaily : BaseModel
    {
        public int BrandId { get; set; }

        public Brand Brand { get; set; }

        public DateTime TimeFrame { get; set; }
    }
}
