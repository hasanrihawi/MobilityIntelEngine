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
    public class ProductsService : BaseService<Product>, IProductsService
    {
        public ProductsService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public async Task<ProductForReturn> Add(ProductForAdd objFoAdd)
        {
            var entity = mapper.Map<Product>(objFoAdd);
            var brand = await unitOfWork.Repository<Brand>().SingleOrDefaultAsync(x => x.Name.ToLower() == objFoAdd.BrandName.ToLower());
            entity.Brand = brand;
            var category = await unitOfWork.Repository<Category>().SingleOrDefaultAsync(x => x.Name.ToLower() == objFoAdd.CategoryName.ToLower());
            entity.Category = category;
            var result = await unitOfWork.Repository<Product>().AddAsync(entity);
            await unitOfWork.CompleteAsync();
            return mapper.Map<ProductForReturn>(result);
        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<Product>();
            spec.AddInclude(x => x.Brand);
            spec.AddInclude(x => x.Category);
            if (searchCriteria?.ProductName != null)
            {
                var editionKeywords = searchCriteria?.ProductName.ToLower().Split(' ');
                foreach (var editionKeyword in editionKeywords.Where(x => !string.IsNullOrWhiteSpace(x)))
                    spec.AddCriteria(x => x.Name.ToLower().Contains(editionKeyword));
            }

            if (searchCriteria?.BrandNames != null && searchCriteria?.BrandNames.Count() > 0)
            {
                Expression<Func<Product, bool>> brandsCondition = c => false;
                foreach (var brandName in searchCriteria?.BrandNames)
                    brandsCondition = brandsCondition.Or(c => c.Brand.Name.ToLower() == brandName.ToLower());
                spec.AddCriteria(brandsCondition);
            }

            if (searchCriteria?.CategoryNames != null && searchCriteria?.CategoryNames.Count() > 0)
            {
                Expression<Func<Product, bool>> categoriesCondition = c => false;
                foreach (var categoryName in searchCriteria?.CategoryNames)
                    categoriesCondition = categoriesCondition.Or(c => c.Category.Name.ToLower() == categoryName.ToLower());
                spec.AddCriteria(categoriesCondition);
            }

            spec.ApplyPaging(searchCriteria.Skip, searchCriteria.Take);
            var result = await unitOfWork.Repository<Product>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }

    }

}
