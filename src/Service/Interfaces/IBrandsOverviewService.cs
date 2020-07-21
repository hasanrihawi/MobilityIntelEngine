
using com.API.Models.ReturnModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IBrandsOverviewService
    {
        public Task<List<BrandOverviewForReturn>> GetByIds(string[] ids);
      
    }
}
