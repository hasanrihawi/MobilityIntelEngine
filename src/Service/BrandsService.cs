using AutoMapper;
using com.API.Models.ReturnModel;
using com.API.Models.SearchModel;
using com.Service.Interfaces;
using com.Shared.Core;
using Microsoft.AspNetCore.Http;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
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

        private readonly IMapper mapper;

        public BrandsService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.currentRequestData = currentRequestData;
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<SearchResult<BrandForReturn>> GetAll()
        {
            var brands = await unitOfWork.Repository<Brand>().SearchAsync();
            var brandForReturn = mapper.Map<SearchResult<BrandForReturn>>(brands);
            return brandForReturn;
        }

        public async Task<BrandForReturn> GetByReferenceId(Guid id)
        {
            var brand = await unitOfWork.Repository<Brand>().GetByReferenceIdAsync(id);
            var brandForReturn = mapper.Map<BrandForReturn>(brand);
            return brandForReturn;
        }


    }
}
