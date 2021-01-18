
using com.API.Models;
using com.API.Models.SearchModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IPricingService
    {
        Task<EditionSearchForReturn[]> GetEditionPricies(List<EditionSearchCriteria> productsCriterias);
    }
}