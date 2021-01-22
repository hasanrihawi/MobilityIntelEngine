using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Microsoft.AspNetCore.Mvc;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.Service
{
    public class AttributeValuesService : BaseService<AttributeValue>, IAttributeValuesService
    {
        public AttributeValuesService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {
        }

        public async Task<AttributeValuesForReturn> AddValue(Guid attributeNameReferenceId, AttributeValueForAdd attributeValueForAdd)
        {
            var attributeName = await unitOfWork.Repository<AttributeName>().GetByReferenceIdAsync(attributeNameReferenceId);

            if (attributeName.AttributeValues.Any(c => c.Value == attributeValueForAdd.Value))
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.DuplicatedEntry);


            var entity = mapper.Map<AttributeValue>(attributeValueForAdd);
            entity.AttributeName = attributeName;
            entity.AttributeNameId = attributeName.Id;

            if(attributeValueForAdd.Sort.HasValue)
            {
                entity.Sort = attributeValueForAdd.Sort.Value;
            }
            else
            {
                var oldSort = attributeName.AttributeValues.Max(s => s.Sort);
                entity.Sort = oldSort + 1;
            }



            var result = await unitOfWork.Repository<AttributeValue>().AddAsync(entity);
            await unitOfWork.CompleteAsync();

            return mapper.Map<AttributeValuesForReturn>(result);
        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<AttributeValue>();
            spec.AddInclude(c => c.AttributeName);
            spec.ApplyOrderBy(c => c.Sort);

            if (searchCriteria != null && searchCriteria.AttributeNameReferenceId.HasValue)
                spec.AddCriteria(x => x.AttributeName.ReferenceId == searchCriteria.AttributeNameReferenceId.Value);
            else
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.MandatoryFieldsNotProvided);

            var result = await unitOfWork.Repository<AttributeValue>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }

        public async Task<AttributeValuesForReturn> Rename(Guid referenceId, AttributeValueForRename attributeValueForAdd)
        {
            var attributeValue = await unitOfWork.Repository<AttributeValue>().GetByReferenceIdAsync(referenceId);

            if (attributeValue == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            await checkAlreadyUsed(attributeValue);

            attributeValue.Value = attributeValueForAdd.Value;

            attributeValue = await unitOfWork.Repository<AttributeValue>().UpdateAsync(attributeValue);
            await unitOfWork.CompleteAsync();

            return mapper.Map<AttributeValuesForReturn>(attributeValue);
        }

        public async Task DeleteValue(Guid referenceId)
        {
            var attributeValue = await unitOfWork.Repository<AttributeValue>().GetByReferenceIdAsync(referenceId);

            if (attributeValue == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            await checkAlreadyUsed(attributeValue);

            await unitOfWork.Repository<AttributeValue>().DeleteByReferenceIdAsync(referenceId);
            await unitOfWork.CompleteAsync();
        }

        public async Task Resort(AttributeValueForResort[] attributeValueForResort)
        {
            foreach (var attributeValue in attributeValueForResort)
            {
                var value = await unitOfWork.Repository<AttributeValue>().GetByReferenceIdAsync(attributeValue.ReferenceId);
                if (value == null)
                    continue;

                value.Sort = attributeValue.Sort;
                await unitOfWork.Repository<AttributeValue>().UpdateAsync(value);
            }

            await unitOfWork.CompleteAsync();
        }

        private async Task checkAlreadyUsed(AttributeValue attributeValue)
        {
            var spec = new SearchCriteriaSpec<SpecificationAttribute>();

            spec.AddCriteria(x => x.AttributeValueId == attributeValue.Id);

            var specificationResult = await unitOfWork.Repository<SpecificationAttribute>().SearchAsync(spec);

            if (specificationResult.Result.Any())
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.AttributeValueAlreadyUsed);
        }
    }
}
