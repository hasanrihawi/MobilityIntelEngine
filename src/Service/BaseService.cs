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
    public abstract class BaseService<TEntity> : IBaseService where TEntity : BaseEntity
    {
        protected readonly ICurrentRequestData currentRequestData;

        protected readonly IUnitOfWork unitOfWork;

        protected readonly IMapper mapper;

        public BaseService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.currentRequestData = currentRequestData;
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public virtual async Task<TReturn> Add<TReturn, TInput>(TInput objFoAdd, bool completeUnit = true)
        {
            var entity = mapper.Map<TEntity>(objFoAdd);
            var result = await unitOfWork.Repository<TEntity>().AddAsync(entity);
            if (completeUnit)
                await unitOfWork.CompleteAsync();
            return mapper.Map<TReturn>(result);
        }

        public async Task Delete(Guid id)
        {
            await unitOfWork.Repository<TEntity>().DeleteByReferenceIdAsync(id);
            await unitOfWork.CompleteAsync();
        }

        public abstract Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null);

        public async Task<TReturn> GetByReferenceId<TReturn>(Guid id)
        {
            var result = await unitOfWork.Repository<TEntity>().GetByReferenceIdAsync(id);
            return mapper.Map<TReturn>(result);
        }

        public async Task<TReturn> Update<TReturn>(TReturn objForUpdate)
        {
            var originalEntity = await unitOfWork.Repository<TEntity>().GetByReferenceIdAsync(currentRequestData.UserReferenceId.Value);
            var finalEntity = mapper.Map(objForUpdate, originalEntity);
            var result = await unitOfWork.Repository<TEntity>().UpdateAsync(finalEntity);
            await unitOfWork.CompleteAsync();
            return mapper.Map<TReturn>(result);
        }

        public async Task MarkAsDeletedAsync(Guid referenceId)
        {
            await unitOfWork.Repository<TEntity>().MarkAsDeletedAsync(referenceId);
            await unitOfWork.CompleteAsync();
        }


    }
}
