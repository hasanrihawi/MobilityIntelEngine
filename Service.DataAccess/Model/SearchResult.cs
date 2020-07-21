using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class SearchResult<T> where T : BaseModel
    {
        public List<T> List { get; set; }
        public int TotalCount { get; set; }
    }
}
