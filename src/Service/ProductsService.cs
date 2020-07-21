using com.API.Models.ReturnModel;
using com.API.Models.SearchModel;
using com.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service
{
    public class ProductsService : IProductsService
    {
        public Task<List<ProductForReturn>> Search(SearchCriteria searchCriteria)
        {
            throw new NotImplementedException();
        }
    }
}
