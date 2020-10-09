using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Service.DataAccess.Model
{
    public class PostComment : BaseEntity
    {
        public long PostId { get; set; }  
        public Post Post { get; set; }
        public string Description { get; set; }
    }
}