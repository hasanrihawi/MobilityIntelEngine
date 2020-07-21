using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.SearchModel
{
    public class SearchCriteria
    {
        public SearchCriteria()
        {
            Take = 20;
            Skip = 0;
        }

        public int Take { get; set; }
        public int Skip { get; set; }
        public string BrandName { get; set; }
        public string CategoryName { get; set; }
        public string Capacity { get; set; }
    }
}
