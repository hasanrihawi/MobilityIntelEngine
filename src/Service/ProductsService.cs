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
                spec.AddCriteria(x => x.Name == searchCriteria.ProductName);
            if (searchCriteria?.BrandName != null)
                spec.AddCriteria(x => x.Brand.Name == searchCriteria.BrandName);
            if (searchCriteria?.CategoryName != null)
                spec.AddCriteria(x => x.Category.Name == searchCriteria.CategoryName);

            var result = await unitOfWork.Repository<Product>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }

    }

}
