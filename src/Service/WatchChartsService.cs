using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace com.Service
{
    public class WatchChartsService : BaseService<WatchList>, IWatchChartsService
    {
        public WatchChartsService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public async Task<WatchChartsForReturn> Add(Guid editionReferenceId)
        {
            var spec = new SearchCriteriaSpec<WatchList>();
            spec.AddCriteria(x => x.UserId == currentRequestData.UserId);
            spec.AddInclude("Editions.Edition");
            var existWatchList = await unitOfWork.Repository<WatchList>().SearchAsync(spec);

            // edition already added to watchlist
            var WatchChartCount = existWatchList.Result[0]?.Editions.Count(e => e.IsExistInWatchChart);
            if (WatchChartCount >= 5)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.AddLimitReachedEntry);
            var edition = existWatchList.Result[0]?.Editions.FirstOrDefault(e => e.Edition.ReferenceId == editionReferenceId);
            if (edition != null)
            {
                edition.IsExistInWatchChart = true;
                var result = await unitOfWork.Repository<WatchList>().UpdateAsync(existWatchList.Result[0]);
                await unitOfWork.CompleteAsync();
                return mapper.Map<WatchChartsForReturn>(result);
            }
            return mapper.Map<WatchChartsForReturn>(existWatchList);
        }

        public async Task<bool> RemoveEdition(Guid editionReferenceId)
        {
            var spec = new SearchCriteriaSpec<WatchList>();
            spec.AddCriteria(x => x.UserId == currentRequestData.UserId);
            spec.AddInclude("Editions.Edition");
            var existWatchList = await unitOfWork.Repository<WatchList>().SearchAsync(spec);

            // edition already added to watchlist
            var edition = existWatchList.Result[0]?.Editions.FirstOrDefault(e => e.Edition.ReferenceId == editionReferenceId);
            if (edition != null)
                edition.IsExistInWatchChart = false;

            var result = await unitOfWork.Repository<WatchList>().UpdateAsync(existWatchList.Result[0]);
            await unitOfWork.CompleteAsync();
            return true;
        }

        public async override Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<WatchList>();
            spec.AddCriteria(x => x.UserId == currentRequestData.UserId);
            spec.AddInclude("Editions.Edition");
            var existWatchList = await unitOfWork.Repository<WatchList>().SearchAsync(spec);
            if (existWatchList.Result.Count > 0)
                existWatchList.Result[0].Editions = existWatchList.Result[0].Editions.Where(x => x.IsExistInWatchChart == true).ToList();
            return mapper.Map<SearchResult<TReturn>>(existWatchList);
        }
    }
}