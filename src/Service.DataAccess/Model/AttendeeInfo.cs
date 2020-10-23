using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Service.DataAccess.Model
{
    public class AttendeeInfo : BaseEntity
    {
        public string FullName { get; set; }
        public string Occupation { get; set; }
        public string Company { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string CurrentResident { get; set; }
    }
}