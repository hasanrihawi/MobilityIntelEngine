using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class LinkActivityForReturn
    {
        public string ReferenceId { get; set; }

        public int LinkId { get; set; }

        public int Status { get; set; }

        public int ResponseStatus { get; set; }

        public string Description { get; set; }
    }
}
