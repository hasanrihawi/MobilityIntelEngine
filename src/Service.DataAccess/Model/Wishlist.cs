using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class Wishlist : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; }

        public List<Edition> Editions { get; set; }
    }
}
