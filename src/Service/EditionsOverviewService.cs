using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service
{
    public class EditionDailyService : BaseService<EditionDaily>, IEditionDailyService
    {
        public EditionDailyService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public async Task<EditionDailyForReturn> GetByIds(Guid[] editionReferenceIds)
        {
            var spec = new SearchCriteriaSpec<EditionDaily>();
            spec.AddInclude(x => x.Edition);
            foreach (var id in editionReferenceIds)
                spec.OrCriteria(x => x.Edition.ReferenceId == id);

            var result = await unitOfWork.Repository<EditionDaily>().SearchAsync(spec);
            var efr = new EditionDailyForReturn
            {
                EditionReferenceId = result.Result[0].Edition.ReferenceId,
                EditionName = result.Result[0].Edition.Name,
                Values = mapper.Map<List<EditionDailyItem>>(result.Result)
            };
            return efr;
        }

        public override Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            throw new NotImplementedException();
        }
    }
}
