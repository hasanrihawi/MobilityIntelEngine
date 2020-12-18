using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Service.Properties;
using com.Shared.Core;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System.Threading.Tasks;

namespace com.Service
{
    public class AttendeeService : BaseService<AttendeeInfo>, IAttendeeService
    {
        private readonly IMailer _mailer;

        public AttendeeService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper, IMailer mailer)
            : base(currentRequestData, unitOfWork, mapper)
        {
            _mailer = mailer;
        }

        public async Task<AttendeeInfoForReturn> Add(AttendeeInfoForAdd objFoAdd)
        {
            var entity = mapper.Map<AttendeeInfo>(objFoAdd);
            var result = await unitOfWork.Repository<AttendeeInfo>().AddAsync(entity);
            await unitOfWork.CompleteAsync();
            var emailBody = Resources.emailtemplate;

            if (objFoAdd.FullName != "Subscriber_Registration")
                await _mailer.SendEmailAsync(objFoAdd.Email, "Mobility Intel Event Registration Confirmation", emailBody);
            return mapper.Map<AttendeeInfoForReturn>(result);
        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<AttendeeInfo>();
            var result = await unitOfWork.Repository<AttendeeInfo>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }

    }
}
