using AutoMapper;
using com.API.Models.SearchModel;
using com.Service.Interfaces;
using com.Shared.Core;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using System;
using System.Threading.Tasks;

namespace com.Service
{
    public class BaseService<TEntity> : IBaseService where TEntity : BaseModel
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

        public async Task<TReturn> Add<TReturn, TInput>(TInput objFoAdd)
        {
            var entity = mapper.Map<TEntity>(objFoAdd);
            var result = await unitOfWork.Repository<TEntity>().AddAsync(entity);
            await unitOfWork.CompleteAsync();
            return mapper.Map<TReturn>(result);
        }

        public async Task Delete(Guid id)
        {
            await unitOfWork.Repository<TEntity>().DeleteByReferenceIdAsync(id);
            await unitOfWork.CompleteAsync();
        }

        public async Task<SearchResult<TReturn>> GetAll<TReturn>()
        {
            var result = await unitOfWork.Repository<TEntity>().SearchAsync();
            return mapper.Map<SearchResult<TReturn>>(result);
        }

        public async Task<TReturn> GetByReferenceId<TReturn>(Guid id)
        {
            var result = await unitOfWork.Repository<TEntity>().GetByReferenceIdAsync(id);
            return mapper.Map<TReturn>(result);
        }

        public async Task<TReturn> Update<TReturn>(TReturn objForUpdate)
        {
            var updatedEntity = mapper.Map<TEntity>(objForUpdate);
            var originalEntity = await unitOfWork.Repository<TEntity>().GetByReferenceIdAsync(updatedEntity.ReferenceId);
            var finalEntity = mapper.Map(objForUpdate, originalEntity);
            var result = await unitOfWork.Repository<TEntity>().UpdateAsync(finalEntity);
            await unitOfWork.CompleteAsync();
            return mapper.Map<TReturn>(result);
        }

    }
}
