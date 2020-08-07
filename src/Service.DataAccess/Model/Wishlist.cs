using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class Wishlist : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; }

        public List<WishlistEditions> Editions { get; set; }
    }


    public class WishlistEditions
    {
        public int WishlistId { get; set; }
        public Wishlist Wishlist { get; set; }

        public int EditionId { get; set; }
        public Edition Edition { get; set; }
    }
}
