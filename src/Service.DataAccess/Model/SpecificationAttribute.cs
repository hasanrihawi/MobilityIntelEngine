namespace Service.DataAccess.Model
{
    //[Owned]
    public class SpecificationAttribute : BaseEntity
    {
        public long SpecificationId { get; set; }

        public Specification Specification { get; set; }

        public AttributeName AttributeName { get; set; }

        public long AttributeNameId { get; set; }

        public AttributeValue AttributeValue { get; set; }

        public long AttributeValueId { get; set; }

        public bool IsEditionAttribute { get; set; }

        public override string ToString()
        {
            if (AttributeName != null && AttributeValue != null)
                return $"{AttributeName.Name}: {AttributeValue.Value}";

            return base.ToString();
        }
    }
}
