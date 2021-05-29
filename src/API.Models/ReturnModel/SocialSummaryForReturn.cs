using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class SocialSummaryForReturn
    {
        public UserBriefForReturn User { get; set; }

        public int FollowingCount { get; set; }
        public int FollowersCount { get; set; }

        public bool FollowedByMe { get; set; }

        public bool BlockByMe { get; set; }
    }
}
