
using com.API.Models;
using System;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IWatchChartsService : IBaseService
    {
        Task<WatchChartsForReturn> Add(Guid editionReferenceId);
        Task<bool> RemoveEdition(Guid editionReferenceId);

    }
}
