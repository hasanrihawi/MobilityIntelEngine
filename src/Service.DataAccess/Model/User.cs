using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class User : BaseModel
    {
        public int Id { get; set; }
        public string ReferenceId { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime UpdateDate { get; set; }
        public int BusinessId { get; set; }
        public Business Business { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public bool EmailVerified { get; set; }
        public string PhoneNumber { get; set; }
        public bool phoneNumberVerified { get; set; }
    }
}
