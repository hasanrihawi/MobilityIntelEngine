using System.Collections.Generic;

namespace Service.DataAccess.Model
{
    public class Post : BaseEntity
    {
        public long UserId { get; set; }
        public User User { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public List<PostComment> Comments { get; set; } = new List<PostComment>();
        public List<PostTopic> Topics { get; set; } = new List<PostTopic>();
    }

    public class PostTopic
    {
        public long PostId { get; set; }
        public Post Post { get; set; }
        public long TopicId { get; set; }
        public Topic Topic { get; set; }
    }
}