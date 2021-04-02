using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class SocialSummary : BaseEntity
    {
        public long UserId { get; set; }
        public User User { get; set; }

        public int FollowingCount { get; set; }
        public int FollowersCount { get; set; }
    }
}
