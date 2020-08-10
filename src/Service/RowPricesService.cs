using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service
{
    public class RowPricesService : BaseService<RowPrice>, IRowPricesService
    {
        public RowPricesService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
                 : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<RowPrice>();


            var result = await unitOfWork.Repository<RowPrice>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }
    }
}
