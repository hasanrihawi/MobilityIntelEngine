
using System;
using System.Collections.Generic;
using System.Text;

namespace SqlGeneratorApp
{
    public class ProductWithLinksItem
    {
        public string Name { get; set; }
        public List<string> AmazonLinks { get; set; }
        public List<string> EbayLinks { get; set; }
    }
}
