using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class BaseModel
    {
        public int Id { get; set; }

        public Guid ReferenceId { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreateDate { get; set; }

        public DateTime UpldateDate { get; set; }
    }
}
