
using com.API.Models;
using com.API.Models.SearchModel;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;

namespace com.Service.Interfaces
{
    public interface IPricingService
    {
        Task<List<EditionSearchForReturn>> GetEditionPricies(Microsoft.AspNetCore.Http.IFormFile stream);
    }
}