using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using LinqKit;
using Microsoft.AspNetCore.Mvc;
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
    public class ProductsService : BaseService<Product>, IProductsService
    {
        private readonly ISpecificationsService specificationsService;

        public ProductsService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper, ISpecificationsService specificationsService)
            : base(currentRequestData, unitOfWork, mapper)
        {
            this.specificationsService = specificationsService;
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

        public async Task<ProductDetailsForReturn> GetProductDetailsByReferenceId(Guid referenceId)
        {
            var spec = new SearchCriteriaSpec<Product>();
            spec.AddCriteria(x => x.ReferenceId == referenceId);
            //spec.AddInclude(x => x.Brand);
            //spec.AddInclude(x => x.Category);
            spec.AddInclude("Category.CategoryAttributes.AttributeName");

            spec.AddInclude("Editions");
            spec.AddInclude("Editions.Attributes");
            spec.AddInclude("Editions.Attributes.AttributeName");
            spec.AddInclude("Editions.Attributes.AttributeValue");

            spec.AddInclude("Editions.Specifications");
            spec.AddInclude("Editions.Specifications.Attributes");
            spec.AddInclude("Editions.Specifications.Attributes.AttributeName");
            spec.AddInclude("Editions.Specifications.Attributes.AttributeValue");

            spec.AddInclude("Editions.Specifications.Links");

            var searchResult = await unitOfWork.Repository<Product>().SearchAsync(spec);
            var product = searchResult.Result.FirstOrDefault();
            if (product == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            var result = new ProductDetailsForReturn
            {
                AttributesNames = product.Category.CategoryAttributes.OrderByDescending(x => x.IsEditionAttribute)
                .ThenBy(x => x.AttributeName.Name).Select(x => new AttributeNameForReturn()
                {
                    AttributeName = x.AttributeName.Name,
                    IsEditionAttribute = x.IsEditionAttribute,
                }).ToList()
            };

            foreach (var edition in product.Editions.Where(e => e.IsDeleted == false))
            {
                foreach (var specification in edition.Specifications.Where(e => e.IsDeleted == false))
                {
                    result.Specifications.Add(new ProductDetailsForReturnItem()
                    {
                        ReferenceId = product.ReferenceId,
                        EditionReferenceId = edition.ReferenceId,
                        EditionName = edition.Name,
                        EditionAveragePrice = edition.CurrentAverage,
                        SpecificationReferenceId = specification.ReferenceId,
                        SpecificationName = specification.Name,
                        SpecificationAveragePrice = specification.CurrentAverage,
                        LinksCount = specification.Links.Where(x => x.IsDeleted == false).Count(),
                        SuccessLinksCount = specification.Links.Where(x => x.IsDeleted == false && x.LastStatus == LinkActivityStatus.Success).Count(),
                        Attributes = matchCategoryAttributesWithSpecAtt(product.Category.CategoryAttributes, specification.Attributes)
                    });
                }
            }

            return result;
        }

        private List<SpecificationAttributeForReturn> matchCategoryAttributesWithSpecAtt(List<CategoryAttribute> categoryAttributes, List<SpecificationAttribute> attributes)
        {
            var finalAttributes = new List<SpecificationAttributeForReturn>();
            foreach (var catAtt in categoryAttributes)
            {
                var att = new SpecificationAttributeForReturn
                {
                    AttributeName = catAtt.AttributeName.Name,
                    AttributeValue = attributes.FirstOrDefault(a => a.AttributeName.Id == catAtt.AttributeName.Id)?.AttributeValue?.Value,
                    IsEditionAttribute = catAtt.IsEditionAttribute,
                };
                finalAttributes.Add(att);
            }
            finalAttributes = finalAttributes.OrderByDescending(x => x.IsEditionAttribute).ThenBy(x => x.AttributeName).ToList();
            return finalAttributes;
        }

        public async Task MarkAsDeletedAllProductTreeAsync(Guid referenceId, ProductForDelete productForDelete)
        {
            var product = await unitOfWork.Repository<Product>().GetByReferenceIdAsync(referenceId, false);

            if (product == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            if (product.Name != productForDelete.Name)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.NameNotMatch);

            var searchCriteriaSpec = new SearchCriteriaSpec<Edition>();
            searchCriteriaSpec.AddCriteria(c => c.ProductId == product.Id);
            searchCriteriaSpec.AddInclude(c => c.Specifications);

            var editions = await unitOfWork.Repository<Edition>().SearchAsync(searchCriteriaSpec);

            foreach (var edition in editions.Result)
            {
                await unitOfWork.Repository<Edition>().MarkAsDeletedAsync(edition.ReferenceId);
                foreach (var specification in edition.Specifications)
                    await specificationsService.MarkAsDeletedAllSpecificationTreeAsync(specification.ReferenceId, false);
            }

            product.Name = $"{product.Name}_Deleted_{DateTime.UtcNow.Ticks}";
            product.IsDeleted = true;
            await unitOfWork.Repository<Product>().UpdateAsync(product);
            await unitOfWork.CompleteAsync();
        }

        public async Task<ProductForReturn> Rename(Guid referenceId, ProductForRename objFoRename)
        {
            var spec = new SearchCriteriaSpec<Product>();
            spec.AddCriteria(c => c.ReferenceId == referenceId);
            spec.AddInclude("Editions");
            spec.AddInclude("Editions.Attributes");
            spec.AddInclude("Editions.Attributes.AttributeName");
            spec.AddInclude("Editions.Attributes.AttributeValue");

            spec.AddInclude("Editions.Specifications");
            spec.AddInclude("Editions.Specifications.Attributes");
            spec.AddInclude("Editions.Specifications.Attributes.AttributeName");
            spec.AddInclude("Editions.Specifications.Attributes.AttributeValue");

            var searchResult = await unitOfWork.Repository<Product>().SearchAsync(spec);
            var product = searchResult.Result.FirstOrDefault();

            if (product == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            if (product.Name != objFoRename.OldName)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.OldNameNotMatch);

            var checkNewNameProuct = await unitOfWork.Repository<Product>().SingleOrDefaultAsync(c =>
                                                                                    c.Name.ToLower() == objFoRename.NewName.ToLower() &&
                                                                                    c.ReferenceId != referenceId &&
                                                                                    c.IsDeleted == false, false);

            if (checkNewNameProuct != null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.DuplicatedEntry);

            product.Name = objFoRename.NewName;

            await unitOfWork.Repository<Product>().UpdateAsync(product);

            foreach (var edition in product.Editions)
            {
                edition.Name = Edition.GetName(product, edition.Attributes.Select(x => new AttributeItem()
                {
                    AttributeName = x.AttributeName,
                    AttributeValue = x.AttributeValue,
                }).ToList());


                await unitOfWork.Repository<Edition>().UpdateAsync(edition);

                foreach (var specification in edition.Specifications)
                {
                    specification.Name = Specification.GetName(product,
                        edition.Attributes.Select(x => new AttributeItem()
                        {
                            AttributeName = x.AttributeName,
                            AttributeValue = x.AttributeValue,
                        }).ToList(),

                        specification.Attributes.Where(c => c.IsEditionAttribute == false).Select(x => new AttributeItem()
                        {
                            AttributeName = x.AttributeName,
                            AttributeValue = x.AttributeValue,
                        }).ToList());

                    await unitOfWork.Repository<Specification>().UpdateAsync(specification);
                }
            }

            await unitOfWork.CompleteAsync();

            var finalProduct = await unitOfWork.Repository<Product>().GetByReferenceIdAsync(referenceId, false);
            return mapper.Map<ProductForReturn>(finalProduct);
        }

        public async Task<ActionResult<SearchResult<ProductWithHealthForReturn>>> FindProductsIncludingHealth(SearchCriteria searchCriteria)
        {
            var spec = new SearchCriteriaSpec<Product>();
            spec.AddInclude(x => x.Brand);
            spec.AddInclude(x => x.Category);
            spec.AddInclude("Editions");
            spec.AddInclude("Editions.Specifications");
            spec.AddInclude("Editions.Specifications.Links");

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

            return mapper.Map<SearchResult<ProductWithHealthForReturn>>(result);
        }
    }

}
