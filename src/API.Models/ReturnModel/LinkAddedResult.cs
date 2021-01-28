using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class LinkAddedResult
    {
        public List<LinkForReturn> NewLinkAdded { get; set; }

        public List<LinkForReturn> AlreadyLinkExisted { get; set; }

        public List<string> InvalidUrl { get; set; }

        public LinkAddedResult()
        {
            NewLinkAdded = new List<LinkForReturn>();
            AlreadyLinkExisted = new List<LinkForReturn>();
            InvalidUrl = new List<string>();
        }
    }
}
