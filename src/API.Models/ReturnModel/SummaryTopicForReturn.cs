using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class SummaryTopicForReturn
    {
        public string ReferenceId { get; set; }
        public string Name { get; set; }
        public int InterestedCount { get; set; }
        public string ProductReferenceId { get; set; }
        public List<EditionForReturn> Editions { get; set; }

        public bool IsFollowing { get; set; }

        public double MinPrice { get; set; }
        public double MaxPrice { get; set; }
        public int EditionCount { get; set; }
    }
}
