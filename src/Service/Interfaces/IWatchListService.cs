
using com.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IWatchListService : IBaseService
    {
        Task<WatchListForReturn> Add(WatchListForAdd objFoAdd);

    }
}
