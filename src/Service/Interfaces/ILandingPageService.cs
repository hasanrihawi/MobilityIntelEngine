
using com.API.Models;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface ILandingPageService
    {
        Task SendMessageByEmail(ContactMessageForAdd contactMessageForAdd);
        Task SendApplyJobByEmail(ApplyJobForAdd applyJobForAdd);
        Task ResponseOnSubmitting(ApplyJobForAdd applyJobForAdd);
    }
}