using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using LinqKit;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace com.Service
{
    public class BrandsService : BaseService<Brand>, IBrandsService
    {
        public BrandsService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<Brand>();
            if (searchCriteria?.BrandNames != null && searchCriteria?.BrandNames.Count() > 0)
            {
                Expression<Func<Brand, bool>> brandsCondition = c => false;
                foreach (var brandName in searchCriteria?.BrandNames)
                    brandsCondition = brandsCondition.Or(c => c.Name.ToLower().Contains(brandName.ToLower()));
                spec.AddCriteria(brandsCondition);
            }

            var result = await unitOfWork.Repository<Brand>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }

    }
}
