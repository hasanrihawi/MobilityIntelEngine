using System.Collections.Generic;

namespace Service.DataAccess.Model
{
    public class Post : BaseEntity
    {
        public long UserId { get; set; }
        public User User { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public List<PostComment> Comments { get; set; }
        public List<PostTopic> Topics { get; set; }
    }
}