
using com.API.Models;
using Microsoft.AspNetCore.Mvc;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IAttributeValuesService : IBaseService
    {
        Task<AttributeValuesForReturn> AddValue(Guid attributeNameReferenceId, AttributeValueForAdd attributeValueForAdd);

        Task<AttributeValuesForReturn> Rename(Guid referenceId, AttributeValueForRename attributeValueForAdd);

        Task DeleteValue(Guid referenceId);

        Task Resort(AttributeValueForResort[] attributeValueForResort);
    }
}
