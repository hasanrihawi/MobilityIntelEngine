using com.API.Models.ReturnModel;
using com.API.Models.SearchModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IProductsService
    {
        public Task<List<ProductForReturn>> Search(SearchCriteria searchCriteria);
    }
}
