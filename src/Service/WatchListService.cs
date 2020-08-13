using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.Consts;
using Microsoft.EntityFrameworkCore.Internal;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace com.Service
{
    public class WatchListService : BaseService<WatchList>, IWatchListService
    {
        public WatchListService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public async Task<WatchListForReturn> Add(WatchListForAdd objFoAdd)
        {
            var spec = new SearchCriteriaSpec<WatchList>();
            //spec.AddInclude(x => x.Editions);
            spec.AddCriteria(x => x.UserId == currentRequestData.UserId);
            spec.AddCriteria(x => x.Editions.Any(x => x.Edition.ReferenceId == objFoAdd.EditionReferenceId));

            var watchList = await unitOfWork.Repository<WatchList>().SearchAsync(spec);
            if (watchList.TotalCount > 0)
                // edition already added to watchlist
                return mapper.Map<WatchListForReturn>(watchList.Result[0]);

            var entity = mapper.Map<WatchList>(objFoAdd);
            if (!currentRequestData.UserId.HasValue)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.NoUserIdFound);
            entity.UserId = currentRequestData.UserId.Value;
            var edition = await unitOfWork.Repository<Edition>().SingleOrDefaultAsync(x => x.ReferenceId == objFoAdd.EditionReferenceId);
            entity.Editions.Add(new WatchListEditions()
            {
                EditionId = edition.Id,
            });
            var result = await unitOfWork.Repository<WatchList>().AddAsync(entity);
            await unitOfWork.CompleteAsync();
            return mapper.Map<WatchListForReturn>(result);
        }

        public async override Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<WatchList>();
            spec.AddInclude("Editions.Edition");
            spec.AddCriteria(x => x.UserId == currentRequestData.UserId);

            var watchList = await unitOfWork.Repository<WatchList>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(watchList);
        }
    }
}
