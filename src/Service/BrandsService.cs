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
    public class BrandsService : IBrandsService
    {
        public ICurrentRequestData currentRequestData { get; }

        public BrandsService(ICurrentRequestData currentRequestData)
        {
            this.currentRequestData = currentRequestData;
        }

        public Task<List<BrandForReturn>> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<BrandForReturn> GetById(string id)
        {
            throw new NotImplementedException();
        }
    }
}
