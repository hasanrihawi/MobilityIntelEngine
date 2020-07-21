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
    public class BrandsOverviewService : IBrandsOverviewService
    {
        public ICurrentRequestData currentRequestData { get; }

        public BrandsOverviewService(ICurrentRequestData currentRequestData)
        {
            this.currentRequestData = currentRequestData;
        }

        public Task<List<BrandOverviewForReturn>> GetByIds(string[] ids)
        {
            throw new NotImplementedException();
        }
    }
}
