using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.AppSettings;
using Microsoft.EntityFrameworkCore;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Linq;
using System.Threading.Tasks;
namespace com.Service
{
    public class LinkActivitiesService : BaseService<LinkActivity>, ILinkActivitiesService
    {
        public LinkActivitiesService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
    : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<LinkActivity>();

            var result = await unitOfWork.Repository<LinkActivity>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }
    }
}
