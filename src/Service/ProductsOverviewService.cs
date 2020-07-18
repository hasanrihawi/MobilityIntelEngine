using com.API.Models.ReturnModel;
using com.Service.Interfaces;
using com.Shared.Core;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace com.Service
{
    public class ProductsOverviewService : IProductsOverviewService
    {
        public ICurrentRequestData currentRequestData { get; }

        public ProductsOverviewService(ICurrentRequestData currentRequestData)
        {
            this.currentRequestData = currentRequestData;
        }

        public async Task<List<ProductOverviewForReturn>> GetByIds(string[] ids)
        {
            return await Task.FromResult(new List<ProductOverviewForReturn> {
            new ProductOverviewForReturn()
            {
                ReferenceId=Guid.NewGuid().ToString(),
                Name="Samsung",
                FullName="Samsung S6 32 GB",
                AveragePrice= 520,
            }});
        }

 
    }
}
