using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.API.Models
{
    public class AttachmentForReturn
    {
        public FileType Type { get; set; }
        public string Url { get; set; }
        public string ThumbUrl { get; set; }
    }
}
