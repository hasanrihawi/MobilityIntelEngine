using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Service.DataAccess.Model
{
    public class Market : BaseEntity
    {
        [Index(IsUnique = true)]
        [Required]
        public string Name { get; set; }
        public TimeSpan OpenAT { get; set; }
        public TimeSpan CloseAt { get; set; }

    }
}
