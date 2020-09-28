using FluentValidation;

namespace com.API.Models
{
    public class BusinessForAdd
    {
        public string Name { get; set; }
        public string Website { get; set; }
        public int? YearEstablish { get; set; }
        public string EinOrVatNumber { get; set; }
        public BusinessField? BusinessField { get; set; }
        public OwnershipType? OwnershipType { get; set; }

        public string Country { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Zip { get; set; }
        public string Address { get; set; }
    }

    public class BusinessValidator : AbstractValidator<BusinessForAdd>
    {
        public BusinessValidator()
        {
            RuleFor(x => x.Name).MinimumLength(2);
            RuleFor(x => x.Website).MinimumLength(6);
            RuleFor(x => x.YearEstablish).NotNull();
            RuleFor(x => x.EinOrVatNumber).MinimumLength(6);
            RuleFor(x => x.BusinessField).NotNull();
            RuleFor(x => x.OwnershipType).NotNull();
        }
    }

}
