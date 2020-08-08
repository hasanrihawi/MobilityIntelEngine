using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class UserForAdd
    {
        public string Code { get; set; }
        public string BusinessName { get; set; }
        public string ExternalReferenceId { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
}
