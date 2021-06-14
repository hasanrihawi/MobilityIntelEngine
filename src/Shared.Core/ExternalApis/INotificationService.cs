using Refit;
using System.Threading.Tasks;

namespace com.Shared.Core
{
    public interface INotificationService
    {
        [Post("/push")]
        Task SendNotification([Header("Authorization")] string authorization, NotificationInfo request);
    }
}
