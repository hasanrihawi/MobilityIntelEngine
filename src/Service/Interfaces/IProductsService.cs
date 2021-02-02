using com.API.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IProductsService : IBaseService
    {
        public Task<ProductForReturn> Add(ProductForAdd objFoAdd);
        Task MarkAsDeletedAllProductTreeAsync(Guid referenceId, ProductForDelete productForDelete);
        Task<ProductForReturn> Rename(Guid referenceId, ProductForRename objFoRename);
        Task<List<ProductDetailsForReturn>> GetProductDetailsByReferenceId(Guid referenceId);
    }
}
