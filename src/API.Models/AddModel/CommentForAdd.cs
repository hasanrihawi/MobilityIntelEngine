using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.API.Models
{
    public class CommentForAdd
    {
        public Guid PostReferenceId { get; set; }
        public string Description { get; set; }
    }
}