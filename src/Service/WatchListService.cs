using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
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
            var entity = mapper.Map<WatchList>(objFoAdd);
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

        public override Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            throw new NotImplementedException();
        }
    }
}
