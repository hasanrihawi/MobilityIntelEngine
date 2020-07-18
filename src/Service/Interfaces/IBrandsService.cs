
using com.API.Models.ReturnModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IBrandsService
    {
        public Task<List<BrandForReturn>> GetAll();
        public Task<BrandForReturn> GetById(string id);

    }
}
