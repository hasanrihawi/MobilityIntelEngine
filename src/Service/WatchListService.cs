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

        public async Task<WatchListForReturn> Add(Guid editionReferenceId)
        {
            var spec = new SearchCriteriaSpec<WatchList>();
            spec.AddCriteria(x => x.UserId == currentRequestData.UserId);
            spec.AddInclude("Editions.Edition");
            spec.AddInclude("Editions.Edition.Product");
            spec.AddInclude("Editions.Edition.Attributes");
            spec.AddInclude("Editions.Edition.Attributes.AttributeName");
            spec.AddInclude("Editions.Edition.Attributes.AttributeValue");
            spec.AddInclude("Editions.Edition.Specification");

            var existWatchList = await unitOfWork.Repository<WatchList>().SearchAsync(spec);
            if (existWatchList.TotalCount > 0)
            {
                // edition already added to watchlist
                if (existWatchList.Result[0].Editions.Any(e => e.Edition.ReferenceId == editionReferenceId))
                    return mapper.Map<WatchListForReturn>(existWatchList.Result[0]);
                var entityToUpdate = existWatchList.Result[0];
                var edition = await unitOfWork.Repository<Edition>().SingleOrDefaultAsync(x => x.ReferenceId == editionReferenceId);
                if (edition == null)
                    throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);
                entityToUpdate.Editions.Add(new WatchListEditions()
                {
                    EditionId = edition.Id,
                });
                var result = await unitOfWork.Repository<WatchList>().UpdateAsync(entityToUpdate);
                await unitOfWork.CompleteAsync();
                return mapper.Map<WatchListForReturn>(result);
            }
            // deprecated: now we are adding watch list when the user is added
            else
            {
                var entityToAdd = new WatchList();

                if (!currentRequestData.UserId.HasValue)
                    throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.NoUserIdFound);
                entityToAdd.UserId = currentRequestData.UserId.Value;

                var edition = await unitOfWork.Repository<Edition>().SingleOrDefaultAsync(x => x.ReferenceId == editionReferenceId);
                if (edition == null)
                    throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);
                entityToAdd.Editions.Add(new WatchListEditions()
                {
                    EditionId = edition.Id,
                });
                var result = await unitOfWork.Repository<WatchList>().AddAsync(entityToAdd);
                await unitOfWork.CompleteAsync();
                return mapper.Map<WatchListForReturn>(result);
            }

        }

        public async Task<bool> RemoveEdition(Guid editionReferenceId)
        {
            var spec = new SearchCriteriaSpec<WatchList>();
            spec.AddCriteria(x => x.UserId == currentRequestData.UserId);
            spec.AddInclude("Editions.Edition");
            var existWatchList = await unitOfWork.Repository<WatchList>().SearchAsync(spec);
            if (existWatchList.TotalCount > 0)
            {
                // edition founded in watchlist, will be removed
                if (existWatchList.Result[0].Editions.Any(e => e.Edition.ReferenceId == editionReferenceId))
                {
                    var entityToUpdate = existWatchList.Result[0];
                    var edition = await unitOfWork.Repository<Edition>().SingleOrDefaultAsync(x => x.ReferenceId == editionReferenceId);
                    entityToUpdate.Editions.Remove(entityToUpdate.Editions.Single(x => x.EditionId == edition.Id));
                    var result = await unitOfWork.Repository<WatchList>().UpdateAsync(entityToUpdate);
                    await unitOfWork.CompleteAsync();
                    return await Task.FromResult(true);
                }
            }
            return await Task.FromResult(false);
        }

        public async override Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<WatchList>();
            spec.AddInclude("Editions.Edition.Product.Brand");
            spec.AddInclude("Editions.Edition.Product.Category");
            spec.AddInclude("Editions.Edition.Attributes.AttributeName");
            spec.AddInclude("Editions.Edition.Attributes.AttributeValue");
            spec.AddCriteria(x => x.UserId == currentRequestData.UserId);
            spec.AddCriteria(x => x.Editions.All(y => y.Edition.IsDeleted == false));

            var watchList = await unitOfWork.Repository<WatchList>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(watchList);
        }
    }
}
