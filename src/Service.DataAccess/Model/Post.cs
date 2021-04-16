using System.Collections.Generic;

namespace Service.DataAccess.Model
{
    public class Post : BaseEntity
    {
        public long UserId { get; set; }
        public User User { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public List<Comment> Comments { get; set; } = new List<Comment>();
        public List<PostTopic> Topics { get; set; } = new List<PostTopic>();
        public List<Attachment> Attachments { get; set; } = new List<Attachment>();
        public List<Reaction> Reactions { get; set; } = new List<Reaction>();
        public List<PostMention> Mentions { get; set; } = new List<PostMention>();


        public int ReactionLikeCount { get; set; }
    }

    public class PostTopic
    {
        public long PostId { get; set; }
        public Post Post { get; set; }
        public long TopicId { get; set; }
        public Topic Topic { get; set; }
    }

    public class PostMention
    {
        public long PostId { get; set; }
        public Post Post { get; set; }
        public long UserId { get; set; }
        public User User { get; set; }
        public string Name { get; set; }
    }

}