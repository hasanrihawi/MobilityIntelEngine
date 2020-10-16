using System;
using System.Collections.Generic;

namespace com.API.Models
{
    public class PostForReturn
    {
        public Guid ReferenceId { get; set; }
        public Guid UserReferenceId { get; set; }
        public string UserFullName { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public List<CommentForReturn> Comments { get; set; }
        public List<TopicForReturn> Topics { get; set; }
    }
}