using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System.Threading.Tasks;

namespace com.Service
{
    public class AttendeeService : BaseService<AttendeeInfo>, IAttendeeService
    {
        public AttendeeService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
            : base(currentRequestData, unitOfWork, mapper)
        {

        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<AttendeeInfo>();
            var result = await unitOfWork.Repository<AttendeeInfo>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }

    }
}
