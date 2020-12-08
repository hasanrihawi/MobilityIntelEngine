using com.API.Models;
using System;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IBaseService
    {
        public Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null);
        public Task<TReturn> GetByReferenceId<TReturn>(Guid id);
        public Task<TReturn> Add<TReturn, TInput>(TInput obj, bool completeUnit = true);
        public Task<TReturn> Update<TReturn>(TReturn obj);
        public Task Delete(Guid id);
        public Task MarkAsDeletedAsync(Guid referenceId);
    }
}
