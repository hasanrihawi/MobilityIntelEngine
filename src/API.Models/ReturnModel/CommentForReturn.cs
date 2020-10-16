using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.API.Models
{
    public class CommentForReturn
    {
        public Guid UserReferenceId { get; set; }
        public string UserFullName { get; set; }

        public Guid ReferenceId { get; set; }
        public string Description { get; set; }
    }
}