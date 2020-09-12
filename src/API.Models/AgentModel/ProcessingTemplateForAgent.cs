using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class ProcessingTemplateForAgent
    {
        public int Sort { get; set; }
        public string StartText { get; set; }
        public string EndText { get; set; }
        public string PriceExpressions { get; set; }
    }
}
