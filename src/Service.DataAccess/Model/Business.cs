using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Service.DataAccess.Model
{
    public class Business : BaseEntity
    {
        [Required]
        public string Name { get; set; }
        public string Website { get; set; }
        public int YearEstablish { get; set; }
        public string EinOrVatNumber { get; set; }
        public BusinessField BusinessField { get; set; }
        public OwnershipType OwnershipType { get; set; }

        public string Country { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Zip { get; set; }
        public string Address { get; set; }
        public DateTime SubscriptionExpire { get; set; }

        public List<User> Users { get; set; }
    }


    public enum BusinessField
    {
        Other,
        Retail,
        Warehouse,
    }

    public enum OwnershipType
    {
        Other,
        SoleProprietorship,
        Partnership,
        Corporation,
    }
}
