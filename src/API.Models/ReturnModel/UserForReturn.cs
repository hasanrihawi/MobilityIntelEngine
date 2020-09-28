using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class UserForReturn
    {
        public int Id { get; set; }
        public string ReferenceId { get; set; }
        public string ExternalReferenceId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public BusinessForReturn Business { get; set; }
        public DateTime BusinessSubscriptionExpire { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public bool EmailVerified { get; set; }
        public string PhoneNumber { get; set; }
        public bool phoneNumberVerified { get; set; }
        public string ImageUrl { get; set; }

    }
}
