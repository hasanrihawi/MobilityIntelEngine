using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.AppSettings;
using Microsoft.EntityFrameworkCore;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace com.Service
{
    public class LinksService : BaseService<Link>, ILinksService
    {
        public LinksService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public async Task<List<LinkForReturn>> Add(LinkForAdd objFoAdd)
        {
            var specification = await unitOfWork.Repository<Specification>().SingleOrDefaultAsync(x => x.ReferenceId == objFoAdd.SpecificationReferenceId);
            var provider = await unitOfWork.Repository<Provider>().SingleOrDefaultAsync(x => x.ReferenceId == objFoAdd.ProviderReferenceId);
            if (specification == null || provider == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            var results = new List<Link>();
            foreach (var url in objFoAdd.Urls)
            {
                if (string.IsNullOrWhiteSpace(url))
                    continue;
                var entity = mapper.Map<Link>(objFoAdd);
                entity.Specification = specification;
                entity.Provider = provider;
                entity.URL = url;
                var result = await unitOfWork.Repository<Link>().AddAsync(entity);
                results.Add(result);
            }
            await unitOfWork.CompleteAsync();
            return mapper.Map<List<LinkForReturn>>(results);
        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<Link>();
            spec.AddInclude(x => x.Specification.Edition.Product.Category);
            spec.AddInclude(x => x.Specification.Edition.Product.Brand);
            spec.AddInclude(x => x.Provider);
            if (searchCriteria?.SpecificationReferenceId != null)
                spec.AddCriteria(x => x.Specification.ReferenceId == searchCriteria.SpecificationReferenceId);
            else
                spec.ApplyPaging(searchCriteria.Skip, searchCriteria.Take);

            var result = await unitOfWork.Repository<Link>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }

        public async Task<Link> BookingLink<TReturn>(TReturn objForUpdate)
        {
            try
            {
                var updatedEntity = mapper.Map<Link>(objForUpdate);
                var originalEntity = await unitOfWork.Repository<Link>().GetByReferenceIdAsync(updatedEntity.ReferenceId);
                var finalEntity = mapper.Map(objForUpdate, originalEntity);
                var result = await unitOfWork.Repository<Link>().UpdateAsync(finalEntity);
                await unitOfWork.CompleteAsync();

                return result;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return null;
            }
        }

        public async Task SetNextTime<TReturn>(TReturn objForUpdate)
        {
            try
            {
                var updatedEntity = mapper.Map<Link>(objForUpdate);

                var originalEntity = await unitOfWork.Repository<Link>().GetByReferenceIdAsync(updatedEntity.ReferenceId);
                originalEntity.NextTime = updatedEntity.NextTime;

                await unitOfWork.Repository<Link>().PatchAsync(originalEntity, p => p.NextTime);

                await unitOfWork.CompleteAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return;
            }
        }

        public async Task<SearchResult<TReturn>> GetReadyToProcess<TReturn>(AppSettings appSettings)
        {
            var spec = new SearchCriteriaSpec<Link>();

            spec.AddCriteria(o => o.NextTime <= DateTime.UtcNow);
            spec.AddCriteria(o => o.IsActive);
            spec.ApplyPaging(0, appSettings.DataCollectorAgentSettings.Page);
            spec.ApplyOrderBy(o => o.NextTime);

            spec.AddInclude(c => c.Provider.Templates);


            var result = await unitOfWork.Repository<Link>().SearchAsync(spec);

            return mapper.Map<SearchResult<TReturn>>(result);
        }

        public async Task<TReturn> GetLinkByRefId<TReturn>(Guid id)
        {
            var spec = new SearchCriteriaSpec<Link>();
            spec.AddCriteria(o => o.ReferenceId == id);
            spec.AddInclude(c => c.Provider.Templates);

            var result = await unitOfWork.Repository<Link>().SearchAsync(spec);

            if (result.TotalCount == 0)
                return default;
            
            return mapper.Map<TReturn>(result.Result.FirstOrDefault());
        }
    }
}
