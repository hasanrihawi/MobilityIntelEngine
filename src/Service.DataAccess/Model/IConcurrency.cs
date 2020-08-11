using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Service.DataAccess.Model
{
    public interface IConcurrency 
    {
        [Timestamp]
        public byte[] Timestamp { get; set; }
    }
}
