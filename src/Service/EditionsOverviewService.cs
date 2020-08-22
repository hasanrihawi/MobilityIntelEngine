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
using System.Threading.Tasks;

namespace com.Service
{
    public class EditionDailyService : BaseService<EditionDaily>, IEditionDailyService
    {
        public EditionDailyService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public async Task<List<EditionDailyForReturn>> GetByIds(Guid[] editionReferenceIds, TimeFrameEnum timeFrameCriteria)
        {
            var finalResults = new List<EditionDailyForReturn>();
            var spec = new SearchCriteriaSpec<EditionDaily>();
            spec.AddInclude(x => x.Edition);
            foreach (var id in editionReferenceIds)
                spec.OrCriteria(x => x.Edition.ReferenceId == id);

            var queryResult = await unitOfWork.Repository<EditionDaily>().SearchAsync(spec);
            var groupedResults =
                queryResult.Result
                    .GroupBy(c => new
                    {
                        c.Edition.ReferenceId,
                        c.Edition.Name,
                    })
                    .Select(gd => new
                    {
                        gd.Key.ReferenceId,
                        EditionName = gd.Key.Name,
                        Values = gd.ToList(),
                    });

            foreach (var res in groupedResults)
            {
                finalResults.Add(new EditionDailyForReturn
                {
                    EditionReferenceId = res.ReferenceId,
                    EditionName = res.EditionName,
                    Values = mapper.Map<List<EditionDailyItem>>(res.Values)
                });
            }

            return finalResults;
        }

        public override Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            throw new NotImplementedException();
        }
    }
}
