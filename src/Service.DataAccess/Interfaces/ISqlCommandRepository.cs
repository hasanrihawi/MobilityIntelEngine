using com.API.Models;
using System.Threading.Tasks;

namespace Service.DataAccess.Interfaces
{
    public interface ISqlCommandRepository
    {
        Task<int> ExecuteSqlCommandAsync(CommandForExecute commandForExecute);
    }
}
