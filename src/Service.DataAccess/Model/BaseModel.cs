using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Service.DataAccess.Model
{
    public class BaseModel
    {
        public int Id { get; set; }

        [Index(IsUnique = true)]
        public Guid ReferenceId { get; set; } = Guid.NewGuid();

        public bool IsDeleted { get; set; }

        public DateTime CreateDate { get; set; }

        public DateTime UpdateDate { get; set; }
    }
}
