namespace com.API.Models
{
    public class BusinessForAdd
    {
        public string Name { get; set; }
        public string Website { get; set; }
        public int YearEstablish { get; set; }

        public BusinessField BusinessField { get; set; }
        public OwnershipType OwnershipType { get; set; }

        public string Country { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Zip { get; set; }
        public string Address { get; set; }
    }
}
