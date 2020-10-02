using com.API.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface ILinkActivitiesService : IBaseService
    {
        Task<SearchResult<TReturn>> GetInfo<TReturn>(SearchCriteria searchCriteria = null);
        Task<SearchResult<LinkStatisticsForReturn>> GetReportedLinks(SearchCriteria searchCriteria);

    }
}
