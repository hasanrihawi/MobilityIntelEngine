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
using System.Collections.Generic;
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

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<Edition>();
            spec.AddInclude(x => x.Product.Brand);
            spec.AddInclude(x => x.Product.Category);
            spec.AddInclude("Attributes.AttributeName");
            spec.AddInclude("Attributes.AttributeValue");
            spec.AddCriteria(x => x.CurrentAverage > 0);

            if (searchCriteria?.ReferenceId != null)
            {
                spec.AddCriteria(x => x.ReferenceId == searchCriteria.ReferenceId.Value);
            }

            if (searchCriteria?.EditionName != null)
            {
                var editionKeywords = searchCriteria?.EditionName.ToLower().Split(' ');
                foreach (var editionKeyword in editionKeywords.Where(x => !string.IsNullOrWhiteSpace(x)))
                    spec.AddCriteria(x => x.Name.ToLower().Contains(editionKeyword));
            }

            if (searchCriteria?.BrandNames != null && searchCriteria?.BrandNames.Count() > 0)
            {
                Expression<Func<Edition, bool>> brandsCondition = c => false;
                foreach (var brandName in searchCriteria?.BrandNames)
                    brandsCondition = brandsCondition.Or(c => c.Product.Brand.Name.ToLower() == brandName.ToLower());
                spec.AddCriteria(brandsCondition);
            }

            if (searchCriteria?.CategoryNames != null && searchCriteria?.CategoryNames.Count() > 0)
            {
                Expression<Func<Edition, bool>> categoriesCondition = c => false;
                foreach (var categoryName in searchCriteria?.CategoryNames)
                    categoriesCondition = categoriesCondition.Or(c => c.Product.Category.Name.ToLower() == categoryName.ToLower());
                spec.AddCriteria(categoriesCondition);
            }

            applySorting(searchCriteria, spec);

            if (searchCriteria?.AttributeCriteria != null && searchCriteria?.AttributeCriteria.Count() > 0)
                foreach (var attcriteria in searchCriteria?.AttributeCriteria)
                {
                    if (attcriteria.AttributeValues.Count() == 0)
                        continue;
                    spec.AddCriteria(x => x.Attributes.Any(a => a.AttributeName.Name == attcriteria.AttributeKey &&
                    attcriteria.AttributeValues.Any(av => av == a.AttributeValue.Value)));
                }
            if (searchCriteria?.MinPrice != null)
                spec.AddCriteria(x => x.CurrentAverage >= searchCriteria.MinPrice.Value);
            if (searchCriteria?.MaxPrice != null)
                spec.AddCriteria(x => x.CurrentAverage <= searchCriteria.MaxPrice.Value);
            spec.ApplyPaging(searchCriteria.Skip, searchCriteria.Take);

            var result = await unitOfWork.Repository<Edition>().SearchAsync(spec);

            var specw = new SearchCriteriaSpec<WatchList>();
            specw.AddInclude("Editions.Edition");
            specw.AddCriteria(x => x.UserId == currentRequestData.UserId);

            if (result.Result != null && result.Result.Count() > 0)
            {
                Expression<Func<WatchList, bool>> editionIdsCondition = c => false;
                foreach (var edition in result.Result)
                    editionIdsCondition = editionIdsCondition.Or(x => x.Editions.Any(x => x.EditionId == edition.Id));
                specw.AddCriteria(editionIdsCondition);
            }

            var watchList = await unitOfWork.Repository<WatchList>().SearchAsync(specw);
            var wL = watchList.Result?.FirstOrDefault();
            if (wL != null)
                foreach (var ed in result.Result)
                    ed.IsExistInWatchList = wL.Editions.Any(x => x.EditionId == ed.Id);

            return mapper.Map<SearchResult<TReturn>>(result);
        }

        public async Task<TReturn> GetById<TReturn>(int id)
        {
            var result = await unitOfWork.Repository<Edition>().GetByIdAsync(id);
            return mapper.Map<TReturn>(result);
        }

        public async Task UpdatePrice(List<Edition> entities)
        {
            foreach (var entity in entities)
                await unitOfWork.Repository<Edition>().PatchAsync(entity,
                p => p.CurrentAverage,
                p => p.Ratio,
                p => p.Highest,
                p => p.Lowest,
                p => p.Open,
                p => p.Close);

            await unitOfWork.CompleteAsync();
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