using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.Consts;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using System.Threading.Tasks;

namespace com.Service
{
    public class BusinessService : BaseService<Business>, IBusinessService
    {
        public BusinessService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public async Task<BusinessForReturn> Add(BusinessForAdd objFoAdd)
        {
            var entity = mapper.Map<Business>(objFoAdd);
            var user = await unitOfWork.Repository<User>().SingleOrDefaultAsync(x => x.ExternalReferenceId == currentRequestData.UserExternalReferenceId);
            if (user.Business != null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.DuplicatedEntry);
            user.Business = entity;
            var result = await unitOfWork.Repository<Business>().AddAsync(entity);
            await unitOfWork.CompleteAsync();
            return mapper.Map<BusinessForReturn>(result);
        }

        public override Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            throw new System.NotImplementedException();
        }

        public async Task<BusinessForReturn> Get()
        {
            var existUser = await unitOfWork.Repository<Business>().SingleOrDefaultAsync(x => x.Id == currentRequestData.UserId.Value);
            if (existUser == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);
            return mapper.Map<BusinessForReturn>(existUser);
        }

        public async Task<BusinessForReturn> GetByName(string name)
        {
            var entity = await unitOfWork.Repository<Business>().SingleOrDefaultAsync(x => x.Name == name);

            if (entity == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            return mapper.Map<BusinessForReturn>(entity);
        }
    }

}
