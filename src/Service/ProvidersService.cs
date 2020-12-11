using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using LinqKit;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace com.Service
{
    public class ProvidersService : BaseService<Provider>, IProvidersService
    {
        public ProvidersService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<Provider>();
            spec.AddInclude(c => c.Templates);
            var result = await unitOfWork.Repository<Provider>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }

        public async Task<SearchResult<Provider>> GetAll()
        {
            var spec = new SearchCriteriaSpec<Provider>();
            spec.AddInclude(c => c.Templates);
            return await unitOfWork.Repository<Provider>().SearchAsync(spec);
        }
    }

}
