using com.API.Models;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface ISpecificationsService : IBaseService
    {
        Task<SpecificationForReturn> Add(SpecificationForAdd objFoAdd, bool useCache = false);

        Task<SearchResult<Specification>> GetSpecificationHasPrice();

        Task UpdatePrice(List<Specification> entity);

        Task MarkAsDeletedAllSpecificationTreeAsync(Guid referenceId, bool completeOperation = true);

        Task<SearchResult<SpecificationForReturn>> FindSpecsWhichMissingLinks(SearchCriteria searchCriteria);
    }
}
