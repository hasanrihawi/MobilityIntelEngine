using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace com.Service
{
    public class SpecificationMonthlyService : BaseService<SpecificationDaily>, ISpecificationMonthlyService
    {

        public SpecificationMonthlyService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public override Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            throw new NotImplementedException();
        }

        public async Task AddRang(List<SpecificationMonthly> objs)
        {
            await unitOfWork.Repository<SpecificationMonthly>().BulkInsert(objs);
            await unitOfWork.CompleteAsync();
        }


        public DateTime? GetLastDate()
        {
            var spec = new SearchCriteriaSpec<SpecificationMonthly>();
            spec.ApplyOrderByDescending(c => c.TimeFrame);
            spec.ApplyPaging(0, 1);


            var result = unitOfWork.Repository<SpecificationMonthly>().SearchAsync(spec).Result;

            if (result.Result.Any())
                return result.Result.First().TimeFrame;
            else
                return null;

        }
    }
}
