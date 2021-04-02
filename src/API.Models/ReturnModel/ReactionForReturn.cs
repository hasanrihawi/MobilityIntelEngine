using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class ReactionForReturn
    {
        public DateTime CreatedDate { get; set; }
        public UserSummaryForReturn User { get; set; }
        public Guid ReferenceId { get; set; }
        public ReactionTypeEnum ReactionType { get; set; }
    }

    public enum ReactionTypeEnum
    {
        Like = 0
    }
}
