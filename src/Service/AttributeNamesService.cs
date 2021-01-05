using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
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
    public class AttributeNamesService : BaseService<AttributeName>, IAttributeNamesService
    {
        public AttributeNamesService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {
        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<AttributeName>();
            spec.AddInclude(x => x.AttributeValues);

            var result = await unitOfWork.Repository<AttributeName>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }
    }
}
