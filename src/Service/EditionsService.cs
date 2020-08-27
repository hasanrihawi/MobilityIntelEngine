using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using LinqKit;
using Microsoft.EntityFrameworkCore.Internal;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace com.Service
{
    public class EditionsService : BaseService<Edition>, IEditionsService
    {
        public EditionsService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        //public async Task<EditionForReturn> Add(EditionForAdd objFoAdd)
        //{
        //    var entity = mapper.Map<Edition>(objFoAdd);
        //    var brand = await unitOfWork.Repository<Brand>().SingleOrDefaultAsync(x => x.Name.ToLower() == objFoAdd.BrandName.ToLower());
        //    entity.Brand = brand;
        //    var category = await unitOfWork.Repository<Category>().SingleOrDefaultAsync(x => x.Name.ToLower() == objFoAdd.CategoryName.ToLower());
        //    entity.Category = category;
        //    var result = await unitOfWork.Repository<Edition>().AddAsync(entity);
        //    await unitOfWork.CompleteAsync();
        //    return mapper.Map<EditionForReturn>(result);
        //}

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            Expression<Func<Edition, bool>> brands = c => c.Product.Brand.Name.ToLower().Contains("brand name 1")
            || c.Product.Brand.Name.ToLower().Contains("brand name 2");

            var spec = new SearchCriteriaSpec<Edition>();
            spec.AddInclude(x => x.Product.Brand);
            spec.AddInclude(x => x.Product.Category);
            spec.AddInclude("Attributes.AttributeName");
            spec.AddInclude("Attributes.AttributeValue");
            if (searchCriteria?.EditionName != null)
                spec.AddCriteria(x => x.Name.ToLower().Contains(searchCriteria.EditionName.ToLower()));

            if (searchCriteria?.BrandNames != null && searchCriteria?.BrandNames.Count() > 0)
            {
                Expression<Func<Edition, bool>> brandsCondition = c => false;
                foreach (var brandName in searchCriteria?.BrandNames)
                    brandsCondition = brandsCondition.Or(c => c.Product.Brand.Name.ToLower().Contains(brandName.ToLower()));
                spec.AddCriteria(brandsCondition);
            }

            if (searchCriteria?.CategoryNames != null && searchCriteria?.CategoryNames.Count() > 0)
            {
                Expression<Func<Edition, bool>> categoriesCondition = c => false;
                foreach (var categoryName in searchCriteria?.CategoryNames)
                    categoriesCondition= categoriesCondition.Or(c => c.Product.Category.Name.ToLower().Contains(categoryName.ToLower()));
                spec.AddCriteria(categoriesCondition);
            }

            applySorting(searchCriteria, spec);

            foreach (var attcriteria in searchCriteria?.AttributeCriteria)
            {
                spec.AddCriteria(x => x.Attributes.Any(a => a.AttributeName.Name == attcriteria.AttributeKey &&
                attcriteria.AttributeValues.Any(av => av == a.AttributeValue.Value)));
            }
            if (searchCriteria?.MinPrice != null)
                spec.AddCriteria(x => x.CurrentAverage >= searchCriteria.MinPrice.Value);
            if (searchCriteria?.MaxPrice != null)
                spec.AddCriteria(x => x.CurrentAverage <= searchCriteria.MaxPrice.Value);
            spec.ApplyPaging(searchCriteria.Skip, searchCriteria.Take);

            var result = await unitOfWork.Repository<Edition>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }

        private void applySorting(SearchCriteria searchCriteria, SearchCriteriaSpec<Edition> spec)
        {
            switch (searchCriteria.OrderByCriteria?.Keyword)
            {
                case KeywordEnum.CurrentAverage:
                    switch (searchCriteria.OrderByCriteria.SortType)
                    {
                        case SortTypeEnum.DESC:
                            spec.ApplyOrderByDescending(x => x.CurrentAverage);
                            break;
                        case SortTypeEnum.ASC:
                        default:
                            spec.ApplyOrderBy(x => x.CurrentAverage);
                            break;
                    }
                    break;
                case KeywordEnum.Ratio:
                    switch (searchCriteria.OrderByCriteria.SortType)
                    {
                        case SortTypeEnum.DESC:
                            spec.ApplyOrderByDescending(x => x.Ratio);
                            break;
                        case SortTypeEnum.ASC:
                        default:
                            spec.ApplyOrderBy(x => x.Ratio);
                            break;
                    }
                    break;
                case KeywordEnum.Name:
                    switch (searchCriteria.OrderByCriteria.SortType)
                    {
                        case SortTypeEnum.DESC:
                            spec.ApplyOrderByDescending(x => x.Name);
                            break;
                        case SortTypeEnum.ASC:
                        default:
                            spec.ApplyOrderBy(x => x.Name);
                            break;
                    }
                    break;
                case KeywordEnum.None:
                default:
                    break;
            }
        }
    }
}