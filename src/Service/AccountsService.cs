using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.Consts;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System.Threading.Tasks;

namespace com.Service
{
    public class AccountsService : BaseService<User>, IAccountsService
    {
        public AccountsService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public async Task<UserForReturn> Add(UserForAdd objFoAdd)
        {
            var existbusiness = await unitOfWork.Repository<Business>().SingleOrDefaultAsync(x => x.Name.ToLower() == objFoAdd.BusinessName.ToLower());
            if (existbusiness != null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.OrganizationAlreadyExists);


            var businessForAdd = await unitOfWork.Repository<Business>().AddAsync(new Business()
            {
                Name = objFoAdd.BusinessName,
            });
            var entity = mapper.Map<User>(objFoAdd);
            entity.Business = businessForAdd;
            var result = await unitOfWork.Repository<User>().AddAsync(entity);
            await unitOfWork.CompleteAsync();
            return mapper.Map<UserForReturn>(result);
        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<User>();
            spec.AddInclude(x => x.Business);
            if (searchCriteria?.UserName != null)
                spec.AddCriteria(x => x.UserName == searchCriteria.UserName);
            if (searchCriteria?.Email != null)
                spec.AddCriteria(x => x.Email == searchCriteria.Email);
            if (searchCriteria?.BusinessName != null)
                spec.AddCriteria(x => x.Business.Name == searchCriteria.BusinessName);

            var result = await unitOfWork.Repository<User>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }

    }

}
