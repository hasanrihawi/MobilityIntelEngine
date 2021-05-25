using com.API.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IPostReportService
    {
        Task Add(PostReportForAdd model);

        public Task<SearchResult<PostReportForReturn>> Find(SearchCriteria searchCriteria = null);
    }
}
