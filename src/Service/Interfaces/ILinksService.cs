using com.API.Models;
using com.API.Models.ReturnModel;
using com.API.Models.SearchModel;
using com.Shared.Core.AppSettings;
using Service.DataAccess.Model;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface ILinksService : IBaseService
    {
        Task<LinkAddedResult> Add(LinkForAdd objFoAdd);
        Task<LinkForReturn> ReportLink(Guid id);

        Task<LinkForReturn> ForceRead(Guid referenceId);

        Task<Link> BookingLink<TReturn>(TReturn obj);

        Task SetNextTime<TReturn>(TReturn obj);

        Task<SearchResult<TReturn>> GetReadyToProcess<TReturn>(AppSettings appSettings);

        Task<List<LinkForAgent>> BookLinks(int[] excludedProviderId);

        Task<TReturn> GetLinkByRefId<TReturn>(Guid id);

        Task<int> FailedLinksCount(int duration);

        Task<int> FailedLinksDeactivate(int duration);

        Task<List<LinksStatusForReturn>> GetLinkStatus(LinksStatusCriteria criteria);
    }
}