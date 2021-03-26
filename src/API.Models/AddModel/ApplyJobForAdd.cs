using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace com.API.Models
{
    public class ApplyJobForAdd
    {
        public string CareerTitle { get; set; }
        public string CareerType { get; set; }
        public string CareerLocation { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string BirthDate { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string PhoneNumber { get; set; }
       // public string Education { get; set; }
       // public string Experience { get; set; }
        public IFormFile File { get; set; }
    }
}