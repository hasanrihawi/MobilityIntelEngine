
using com.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IPricingService
    {
        Task<EditionSearchForReturn[]> GetEditionPricies(List<string> productNames);
    }
}