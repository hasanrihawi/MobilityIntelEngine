using com.API.Models;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface ISeedService
    {
        Task<int> ExecuteSqlCommandAsync(CommandForExecute commandForExecute);
    }
}
