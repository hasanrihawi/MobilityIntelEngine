using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class MarketForReturn
    {
        public string Name { get; set; }
        public TimeSpan OpenAT { get; set; }
        public TimeSpan CloseAt { get; set; }
    }
}
