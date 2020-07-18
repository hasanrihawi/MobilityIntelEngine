
using com.API.Models.ReturnModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IProductsOverviewService
    {
        public Task<List<ProductOverviewForReturn>> GetByIds(string[] ids);
      
    }
}
