using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public interface IBaseAudit
    {
        public int CreatedById { get; set; }
        public User CreatedBy { get; set; }



    }
}
