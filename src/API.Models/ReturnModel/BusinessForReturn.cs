using System;

namespace com.API.Models
{
    public class BusinessForReturn
    {
        public Guid ReferenceId { get; set; }
        public string Name { get; set; }
        public string Website { get; set; }
        public int YearEstablish { get; set; }
        public string EinOrVatNumber { get; set; }
        public string BusinessField { get; set; }
        public string OwnershipType { get; set; }

        public string Country { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Zip { get; set; }
        public string Address { get; set; }
        public DateTime SubscriptionExpire { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
