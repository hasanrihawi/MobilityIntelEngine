using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class WatchListForReturn
    {
        public Guid ReferenceId { get; set; }
        public List<EditionForReturn> Editions { get; set; }
    }
}