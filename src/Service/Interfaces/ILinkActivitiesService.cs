using com.API.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface ILinkActivitiesService : IBaseService
    {
        Task<SearchResult<LinkStatisticsForReturn>> GetLinksStatistics(SearchCriteria searchCriteria);
        Task<ActionResult<SearchResult<LinkForReturn>>> GetReportedLinks(SearchCriteria searchCriteria);
        Task<ActionResult<SearchResult<LinkForReturn>>> GetDeactivatedLinks(SearchCriteria searchCriteria);
        Task<ActionResult<SearchResult<LinkActivityForReturn>>> GetLastActivitiesByLinkId(Guid linkReferenceId);
    }
}
