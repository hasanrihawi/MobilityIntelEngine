using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class Link : BaseModel, IBaseAudit
    {
        public Specification Specification { get; set; }
        public int SpecificationId { get; set; }

        public Provider Provider { get; set; }
        public int ProviderId { get; set; }

        public bool IsActive { get; set; }
        public string URL { get; set; }

        public int CreatedById { get; set; }
        public User CreatedBy { get; set; }

    }
}
