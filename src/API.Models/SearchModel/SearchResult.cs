using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.SearchModel
{
    public class SearchResult<T>
    {
        public List<T> Result { get; set; }
        public int TotalCount { get; set; }
    }
}
