using System;
using System.Collections.Generic;

namespace com.API.Models
{
    public class WatchChartsForReturn
    {
        public List<WatchChartsItem> Editions { get; set; }
    }

    public class WatchChartsItem
    {
        public Guid EditionReferenceId { get; set; }
        public string EditionName { get; set; }
    }
}