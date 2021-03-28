using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class UserProfileForReturn
    {
        #region UserInfo
        public string ReferenceId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string ImageUrl { get; set; }
        public DateTime CreatedDate { get; set; }
        #endregion

        #region BusinessInfo
        public string BusinessName { get; set; }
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
        #endregion
    }

}
