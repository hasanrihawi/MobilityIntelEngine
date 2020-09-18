using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Microsoft.EntityFrameworkCore.Internal;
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
        public SpecificationsService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public async Task<SpecificationForReturn> Add(SpecificationForAdd objFoAdd)
        {
            var productSpec = new SearchCriteriaSpec<Product>();
            productSpec.AddCriteria(x => x.ReferenceId == objFoAdd.ProductReferenceId);
            productSpec.AddInclude("Category.CategoryAttributes.AttributeName");
            productSpec.AddInclude("Editions.Attributes.AttributeName");
            productSpec.AddInclude("Editions.Attributes.AttributeValue");
            productSpec.AddInclude("Editions.Specifications.Attributes");
            var products = await unitOfWork.Repository<Product>().SearchAsync(productSpec);
            if (products.Result.Count == 0)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            var product = products.Result[0];

            var categoryEditionAtt = product.Category.CategoryAttributes
                .Where(x => x.IsEditionAttribute).Select(x => x.AttributeName).ToList();

            List<AttributeItem> attributesForAdd_All = objFoAdd.Attributes.Select(x => new AttributeItem
            {
                AttributeName = unitOfWork.Repository<AttributeName>().GetByReferenceIdAsync(x.AttributeNameReferenceId).GetAwaiter().GetResult(),
                AttributeValue = unitOfWork.Repository<AttributeValue>().GetByReferenceIdAsync(x.AttributeValueReferenceId).GetAwaiter().GetResult(),
            }).ToList();

            var attributesForAdd_Edition = attributesForAdd_All.Where(o => categoryEditionAtt.Select(x => x.ReferenceId).Contains(o.AttributeName.ReferenceId));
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
                var newEdtion = new Edition()
                {
                    Product = product,
                    Attributes = attributesForAdd_Edition.Select(x => new EditionAttribute()
                    {
                        AttributeName = x.AttributeName,
                        AttributeValue = x.AttributeValue,
                    }).ToList(),
                    Name = $"{product.Name}: {string.Join(' ', attributesForAdd_Edition.Select(x => x.AttributeValue.Value))}",
                    Specifications = new List<Specification>()
                    {
                        new Specification()
                        {
                            Name = $"{product.Name}: {string.Join(' ', attributesForAdd_All.Select(x => x.AttributeValue.Value))}",
                            Attributes = attributesForAdd_All.Select(x => new SpecificationAttribute()
                            {
                                AttributeName = x.AttributeName,
                                AttributeValue = x.AttributeValue,
                            }).ToList(),
                        }
                    }
                };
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
                    var att = spec.Attributes.Where(o => attributesForAdd_All.Select(x => x.AttributeValue.ReferenceId).Contains(o.AttributeValue.ReferenceId));
                    if (att.Count() > 0 && att.Count() == spec.Attributes.Count())
                    {
                        existSpecification = spec;
                        break;
                    }
                }
                if (existSpecification != null)
                    throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.DuplicatedEntry);

                var specification = new Specification()
                {
                    Name = $"{product.Name}: {string.Join(' ', attributesForAdd_All.Select(x => x.AttributeValue.Value))}",
                    Edition = existEdtion,
                    Attributes = attributesForAdd_All.Select(x => new SpecificationAttribute()
                    {
                        AttributeName = x.AttributeName,
                        AttributeValue = x.AttributeValue,
                    }).ToList(),
                };
                var result = await unitOfWork.Repository<Specification>().AddAsync(specification);
                await unitOfWork.CompleteAsync();
                return mapper.Map<SpecificationForReturn>(result);
            }
        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<Specification>();
            spec.AddInclude("Attributes.AttributeName");
            spec.AddInclude("Attributes.AttributeValue");

            if (searchCriteria != null && searchCriteria.ProductReferenceId.HasValue)
                spec.AddCriteria(x => x.Edition.Product.ReferenceId == searchCriteria.ProductReferenceId.Value);

            var result = await unitOfWork.Repository<Specification>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }
    }

    internal class AttributeItem
    {
        public AttributeName AttributeName { get; set; }
        public AttributeValue AttributeValue { get; set; }
    }
}