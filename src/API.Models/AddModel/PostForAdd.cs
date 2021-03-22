using System.Collections.Generic;

namespace com.API.Models
{
    public class PostForAdd
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public List<TopicForAdd> Topics { get; set; }
        public List<AttachmentForAdd> Attachments { get; set; }
    }
}