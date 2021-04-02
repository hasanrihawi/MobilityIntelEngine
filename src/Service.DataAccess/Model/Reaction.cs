using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class Reaction : BaseEntity
    {
        public long UserId { get; set; }
        public User User { get; set; }
        public long PostId { get; set; }
        public Post Post { get; set; }
        public ReactionTypeEnum ReactionType { get; set; }
    }

    public enum ReactionTypeEnum
    {
        Like = 0
    }
}
