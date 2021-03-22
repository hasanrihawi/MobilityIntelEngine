using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Service.DataAccess.Model
{
    public class Attachment : BaseEntity
    {
        public long PostId { get; set; }  
        public Post Post { get; set; }
        public FileType Type { get; set; }
        public string Url { get; set; }
    }

    public enum FileType
    {
        Image,
        Video,
    }
}