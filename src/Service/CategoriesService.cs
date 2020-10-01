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
    public class CategoriesService : BaseService<Category>, ICategoriesService
    {
        public CategoriesService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<Category>();
            if (searchCriteria?.CategoryNames != null && searchCriteria?.CategoryNames.Count() > 0)
            {
                Expression<Func<Category, bool>> categoriesCondition = c => false;
                foreach (var categoryName in searchCriteria?.CategoryNames)
                    categoriesCondition = categoriesCondition.Or(c => c.Name.ToLower().Contains(categoryName.ToLower()));
                spec.AddCriteria(categoriesCondition);
            }
            spec.AddInclude("CategoryAttributes.AttributeName.AttributeValues");

            if (searchCriteria != null && searchCriteria.ReferenceId.HasValue)
                spec.AddCriteria(x => x.ReferenceId == searchCriteria.ReferenceId.Value);
            var result = await unitOfWork.Repository<Category>().SearchAsync(spec);
            foreach (var cat in result.Result)
            {
                if (searchCriteria == null || searchCriteria.IsEditionAttribute)
                    cat.CategoryAttributes = cat.CategoryAttributes.Where(x => x.IsEditionAttribute == true).ToList();

                foreach (var catt in cat.CategoryAttributes)
                    catt.AttributeName.AttributeValues = catt.AttributeName.AttributeValues.OrderBy(x => x.Sort).ToList();
            }
            return mapper.Map<SearchResult<TReturn>>(result);
        }
    }
}
