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
    public class LinksService : BaseService<Link>, ILinksService
    {
        public LinksService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<Link>();


            var result = await unitOfWork.Repository<Link>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }

        public async Task<bool> BookingLink<TReturn>(TReturn objForUpdate)
        {
            try
            {
                var updatedEntity = mapper.Map<Link>(objForUpdate);
                var originalEntity = await unitOfWork.Repository<Link>().GetByReferenceIdAsync(updatedEntity.ReferenceId);
                var finalEntity = mapper.Map(objForUpdate, originalEntity);
                var result = await unitOfWork.Repository<Link>().UpdateAsync(finalEntity);
                await unitOfWork.CompleteAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return false;
            }
        }

        public async Task<SearchResult<TReturn>> GetActiveLinks<TReturn>(AppSettings appSettings)
        {
            var spec = new SearchCriteriaSpec<Link>();

            //spec.AddCriteria(o => o.NextTime <= DateTime.UtcNow);
            spec.AddCriteria(o => o.IsActive);
            spec.ApplyPaging(0, appSettings.DataCollectorAgentSettings.Page);
            spec.ApplyOrderBy(o => o.NextTime);

            spec.AddInclude(c => c.Provider);


            var result = await unitOfWork.Repository<Link>().SearchAsync(spec);

            return mapper.Map<SearchResult<TReturn>>(result);
        }
    }
}
