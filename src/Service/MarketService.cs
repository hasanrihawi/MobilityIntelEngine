using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Threading.Tasks;

namespace com.Service
{
    public class MarketService : BaseService<Market>, IMarketService
    {
        public MarketService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<Market>();

            var result = await unitOfWork.Repository<Market>().SearchAsync();
            return mapper.Map<SearchResult<TReturn>>(result);
        }
    }
}
