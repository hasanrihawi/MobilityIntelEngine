using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.API.Models
{
    public class CommentForReturn
    {
        public DateTime CreatedDate { get; set; }
        public UserSummaryForReturn User { get; set; }
        public Guid ReferenceId { get; set; }
        public string Description { get; set; }
    }
}