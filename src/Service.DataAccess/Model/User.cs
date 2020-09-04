using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Service.DataAccess.Model
{
    public class User : BaseEntity
    {
        [Index(IsUnique = true)]
        public string ExternalReferenceId { get; set; }
        public long? BusinessId { get; set; }
        public Business Business { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string ImageUrl { get; set; }
        public bool EmailVerified { get; set; }
        public string PhoneNumber { get; set; }
        public bool PhoneNumberVerified { get; set; }
    }
}
