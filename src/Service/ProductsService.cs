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
    public class ProductsService : BaseService<Brand>, IProductsService
    {
        public ProductsService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<Brand>();
            //if (searchCriteria?.AttributeCriteria != null)
            //    spec.And(x => x.Name == searchCriteria.BrandName);

            var result = await unitOfWork.Repository<Brand>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }

    }

}
