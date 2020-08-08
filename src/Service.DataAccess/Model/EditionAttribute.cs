using Microsoft.EntityFrameworkCore;

namespace Service.DataAccess.Model
{
    public class EditionAttribute : BaseEntity
    {
        public int EditionId { get; set; }
        public Edition Edition { get; set; }

        public AttributeName AttributeName { get; set; }

        public int AttributeNameId { get; set; }

        public AttributeValue AttributeValue { get; set; }

        public int AttributeValueId { get; set; }

        public override string ToString()
        {
            if (AttributeName != null && AttributeValue != null)
                return $"{AttributeName.Name}: {AttributeValue.Value}";

            return base.ToString();
        }
    }
}
