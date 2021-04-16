using System;
using System.Collections.Generic;

namespace com.API.Models
{
    public class PostForReturn
    {
        public Guid ReferenceId { get; set; }
        public DateTime CreatedDate { get; set; }
        public UserSummaryForReturn User { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int ReactionLikeCount { get; set; }
        public ReactionForReturn CurrentUserReaction { get; set; }
        public List<CommentForReturn> Comments { get; set; }
        public List<TopicForReturn> Topics { get; set; }
        public List<AttachmentForReturn> Attachments { get; set; }
        public List<MentionForReturn> Mentions { get; set; } = new List<MentionForReturn>();
    }
}