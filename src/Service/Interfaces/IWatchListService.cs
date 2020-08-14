
using com.API.Models;
using System;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IWatchListService : IBaseService
    {
        Task<WatchListForReturn> Add(Guid editionReferenceId);
        Task<bool> RemoveEdition(Guid editionReferenceId);

    }
}
