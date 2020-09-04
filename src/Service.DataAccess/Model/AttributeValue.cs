using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class AttributeValue : BaseEntity, IBaseAudit
    {
        public long AttributeNameId { get; set; }

        public AttributeName AttributeName { get; set; }

        public string Value { get; set; }
        public long CreatedById { get; set; }
        public int Sort { get; set; }
        public User CreatedBy { get; set; }

        public override string ToString()
        {
            if (AttributeName != null)
                return $"{AttributeName.Name}: {Value}";

            return $"{AttributeNameId}: {Value}";
        }
    }
}
