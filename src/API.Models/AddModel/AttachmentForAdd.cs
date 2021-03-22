using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.API.Models
{
    public class AttachmentForAdd
    {
        public FileType Type { get; set; }
        public string Url { get; set; }
    }

    public enum FileType
    {
        Image,
        Video,
    }
}
