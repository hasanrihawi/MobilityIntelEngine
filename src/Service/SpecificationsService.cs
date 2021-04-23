using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Microsoft.Extensions.Caching.Memory;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace com.Service
{
    public class SpecificationsService : BaseService<Specification>, ISpecificationsService
    {
        private readonly IMemoryCache memoryCache;

        public SpecificationsService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper, IMemoryCache memoryCache)
            : base(currentRequestData, unitOfWork, mapper)
        {
            this.memoryCache = memoryCache;
        }

        public async Task<SpecificationForReturn> Add(SpecificationForAdd objFoAdd, bool useCache = false)
        {
            var productSpec = new SearchCriteriaSpec<Product>();
            productSpec.AddCriteria(x => x.ReferenceId == objFoAdd.ProductReferenceId);
            productSpec.AddInclude("Category.CategoryAttributes.AttributeName");
            productSpec.AddInclude("Editions.Attributes.AttributeName");
            productSpec.AddInclude("Editions.Attributes.AttributeValue");
            productSpec.AddInclude("Editions.Specifications.Attributes.AttributeName");
            productSpec.AddInclude("Editions.Specifications.Attributes.AttributeValue");
            var products = await unitOfWork.Repository<Product>().SearchAsync(productSpec);
            if (products.Result.Count == 0)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            var product = products.Result[0];

            var categoryEditionAtt = product.Category.CategoryAttributes
                .Where(x => x.IsEditionAttribute).Select(x => x.AttributeName).ToList();
            var categorySpecificationAtt = product.Category.CategoryAttributes
                .Where(x => x.IsEditionAttribute == false).Select(x => x.AttributeName).ToList();

            List<AttributeItem> attributesForAdd_All = objFoAdd.Attributes.Select(x => retrieveAttributeItem(x, useCache)).ToList();

            var attributesForAdd_Edition = attributesForAdd_All.Where(o => categoryEditionAtt.Select(x => x.ReferenceId).Contains(o.AttributeName.ReferenceId)).ToList();
            var attributesForAdd_Specification = attributesForAdd_All.Where(o => categorySpecificationAtt.Select(x => x.ReferenceId).Contains(o.AttributeName.ReferenceId)).ToList();

            if (attributesForAdd_Edition.Count() != categoryEditionAtt.Count())
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.MandatoryFieldsNotProvided);


            Edition existEdtion = null;
            foreach (var edition in product.Editions)
            {
                var att = edition.Attributes.Where(o => attributesForAdd_Edition.Select(x => x.AttributeValue.ReferenceId).Contains(o.AttributeValue.ReferenceId));
                if (att.Count() > 0 && att.Count() == edition.Attributes.Count())
                {
                    existEdtion = edition;
                    break;
                }
            }
            // check if the new edition already created, otherwise create it
            if (existEdtion == null)
            {
                var newEdtion = Edition.Create(product, attributesForAdd_Edition, attributesForAdd_Specification);
                var result = await unitOfWork.Repository<Edition>().AddAsync(newEdtion);
                await unitOfWork.CompleteAsync();
                return mapper.Map<SpecificationForReturn>(result.Specifications[0]);
            }
            else
            {
                // check if the new specification already created, otherwise create it
                Specification existSpecification = null;
                foreach (var spec in existEdtion.Specifications)
                {
                    if (spec.Attributes.Count() != attributesForAdd_All.Count())
                        continue;
                    var matchedAtt = spec.Attributes.Where(o => attributesForAdd_All.Select(x => x.AttributeValue.ReferenceId).Contains(o.AttributeValue.ReferenceId)).ToList();
                    if (matchedAtt.Count() > 0 && matchedAtt.Count() == spec.Attributes.Count() && matchedAtt.Count() == attributesForAdd_All.Count())
                    {
                        existSpecification = spec;
                        break;
                    }
                }
                if (existSpecification != null)
                    throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.DuplicatedEntry);

                var specification = Specification.Create(product, attributesForAdd_Edition, attributesForAdd_Specification, existEdtion);

                var result = await unitOfWork.Repository<Specification>().AddAsync(specification);
                await unitOfWork.CompleteAsync();
                return mapper.Map<SpecificationForReturn>(result);
            }
        }

        private AttributeItem retrieveAttributeItem(SpecificationAttributeForAdd x, bool useCache)
        {
            AttributeName attribute = null;

            if (useCache)
                attribute = memoryCache.GetOrCreate($"attribute {x.AttributeName} {currentRequestData.CorrelationId.ToString()}", entry =>
                {
                    entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(5));

                    var result = unitOfWork.Repository<AttributeName>().SingleOrDefaultAsync(y => y.Name == x.AttributeName).GetAwaiter().GetResult();

                    return result;
                });
            else
                attribute = unitOfWork.Repository<AttributeName>().SingleOrDefaultAsync(y => y.Name == x.AttributeName).GetAwaiter().GetResult();


            if (attribute == null)
            {
                throw new Exception($"Attribute Name is not found {x.AttributeName}");
            }


            var value = attribute.AttributeValues.SingleOrDefault(c => c.Value.ToLower() == x.AttributeValue.ToLower());

            if (value == null)
                value = attribute.AttributeValues.SingleOrDefault(c => c.Value.Replace(" ", "") == x.AttributeValue.Replace(" ", ""));

            if (value == null)
                throw new Exception($"Sepc value is not found {x.AttributeName} : {x.AttributeValue}");

            return new AttributeItem
            {
                AttributeName = attribute,
                AttributeValue = value,
            };
        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<Specification>();
            spec.AddInclude("Edition.Product");
            spec.AddInclude("Attributes.AttributeName");
            spec.AddInclude("Attributes.AttributeValue");

            if (searchCriteria != null && searchCriteria.ProductReferenceId.HasValue)
                spec.AddCriteria(x => x.Edition.Product.ReferenceId == searchCriteria.ProductReferenceId.Value);
            else
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.MandatoryFieldsNotProvided);

            var result = await unitOfWork.Repository<Specification>().SearchAsync(spec);
            foreach (var res in result.Result)
                res.Attributes = res.Attributes.OrderBy(x => x.AttributeName.Name).ToList();
            return mapper.Map<SearchResult<TReturn>>(result);
        }

        public async Task<SearchResult<SpecificationForReturn>> FindSpecsWhichMissingLinks(SearchCriteria searchCriteria)
        {
            var spec = new SearchCriteriaSpec<Specification>();
            spec.AddInclude("Edition.Product.Category");
            spec.AddInclude("Edition.Product.Brand");
            spec.AddCriteria(x => x.Links.Count() == 0);

            spec.ApplyPaging(searchCriteria.Skip, searchCriteria.Take);
            if (searchCriteria?.ProductName != null)
                spec.AddCriteria(x => x.Edition.Product.Name == searchCriteria.ProductName);

            if (searchCriteria.BrandNames?.FirstOrDefault() != null)
                spec.AddCriteria(x => x.Edition.Product.Brand.Name == searchCriteria.BrandNames.First());

            if (searchCriteria.CategoryNames?.FirstOrDefault() != null)
                spec.AddCriteria(x => x.Edition.Product.Category.Name == searchCriteria.CategoryNames.First());

            applySorting(searchCriteria, spec);

            var result = await unitOfWork.Repository<Specification>().SearchAsync(spec);
            return mapper.Map<SearchResult<SpecificationForReturn>>(result);
        }

        public async Task UpdatePrice(List<Specification> entities)
        {
            foreach (var entity in entities)
                await unitOfWork.Repository<Specification>().PatchAsync(entity,
                    p => p.CurrentAverage,
                    p => p.Ratio,
                    p => p.Highest,
                    p => p.Lowest,
                    p => p.Open,
                    p => p.Close);

            await unitOfWork.CompleteAsync();
        }

        public async Task<SearchResult<Specification>> GetSpecificationHasPrice()
        {
            var spec = new SearchCriteriaSpec<Specification>();
            spec.ApplyPaging(0, 30000);
            spec.AddCriteria(c => c.CurrentAverage > 0);

            var result = await unitOfWork.Repository<Specification>().SearchAsync(spec);

            return result;
        }

        public async Task MarkAsDeletedAllSpecificationTreeAsync(Guid referenceId, bool completeOperation = true)
        {
            var specification = await unitOfWork.Repository<Specification>().GetByReferenceIdAsync(referenceId, false);

            if (specification == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            var spec = new SearchCriteriaSpec<Link>();
            spec.ApplyPaging(0, 30000);
            spec.AddCriteria(c => c.SpecificationId == specification.Id);
            var links = await unitOfWork.Repository<Link>().SearchAsync(spec);

            foreach (var link in links.Result)
            {
                await unitOfWork.Repository<Link>().MarkAsDeletedAsync(link.ReferenceId);
            }

            //await unitOfWork.Repository<Specification>().MarkAsDeletedAsync(referenceId);

            specification.Name = $"{specification.Name}_Deleted_{DateTime.UtcNow.Ticks}";
            specification.IsDeleted = true;
            await unitOfWork.Repository<Specification>().UpdateAsync(specification);



            if (completeOperation)
                await unitOfWork.CompleteAsync();
        }

        private void applySorting(SearchCriteria searchCriteria, SearchCriteriaSpec<Specification> spec)
        {
            switch (searchCriteria.OrderByCriteria?.Keyword)
            {
                case KeywordEnum.CreatedDate:
                    switch (searchCriteria.OrderByCriteria.SortType)
                    {
                        case SortTypeEnum.DESC:
                            spec.ApplyOrderByDescending(x => x.CreatedDate);
                            break;
                        case SortTypeEnum.ASC:
                        default:
                            spec.ApplyOrderBy(x => x.CreatedDate);
                            break;
                    }
                    break;
                case KeywordEnum.SpecificationName:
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
                case KeywordEnum.ProductName:
                    switch (searchCriteria.OrderByCriteria.SortType)
                    {
                        case SortTypeEnum.DESC:
                            spec.ApplyOrderByDescending(x => x.Edition.Product.Name);
                            break;
                        case SortTypeEnum.ASC:
                        default:
                            spec.ApplyOrderBy(x => x.Edition.Product.Name);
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