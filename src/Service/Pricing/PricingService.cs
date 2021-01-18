using com.API.Models;
using com.API.Models.SearchModel;
using com.Service.Interfaces;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service
{
    public class PricingService : IPricingService
    {
        private readonly IEditionSearchEngineService editionSearchEngineService;

        public PricingService(IEditionSearchEngineService editionSearchEngineService)
        {
            this.editionSearchEngineService = editionSearchEngineService;
        }

        public Task<EditionSearchForReturn[]> GetEditionPricies(List<EditionSearchCriteria> productsCriterias)
        {
            ConcurrentBag<EditionSearchForReturn> results = new ConcurrentBag<EditionSearchForReturn>();
            Parallel.ForEach(productsCriterias, async productCriteria =>
            {
                var res = await editionSearchEngineService.Search(productCriteria);
                results.Add(res);
            });
            return Task.FromResult(results.ToArray());
        }
    }
}