using System;
using System.Collections.Generic;

namespace com.API.Models
{
    public class PostForAdd
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public List<TopicForAdd> Topics { get; set; }
        public List<AttachmentForAdd> Attachments { get; set; }

        public List<MentionForAdd> Mentions { get; set; }
    }

    public class MentionForAdd
    {
        public string Name { get; set; }

        public Guid ReferenceId { get; set; }
    }
}