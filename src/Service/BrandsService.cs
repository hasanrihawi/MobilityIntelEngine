using com.API.Models.ReturnModel;
using com.Service.Interfaces;
using com.Shared.Core;
using Microsoft.AspNetCore.Http;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace com.Service
{
    public class BrandsService : IBrandsService
    {
        private ICurrentRequestData currentRequestData { get; }
        private IUnitOfWork unitOfWork { get; }

        public BrandsService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork)
        {
            this.currentRequestData = currentRequestData;
            this.unitOfWork = unitOfWork;
        }

        public Task<List<BrandForReturn>> GetAll()
        {
            throw new NotImplementedException();
        }

        public async Task<BrandForReturn> GetByReferenceId(Guid id)
        {
            var model = await unitOfWork.Repository<Brand>().GetByReferenceIdAsync(id);
            unitOfWork.Complete();
            return await Task.FromResult<BrandForReturn>(null);

        }
    }
}
