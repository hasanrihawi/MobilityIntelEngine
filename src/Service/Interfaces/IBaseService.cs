using com.API.Models.SearchModel;
using System;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IBaseService
    {
        public Task<SearchResult<TReturn>> GetAll<TReturn>();
        public Task<TReturn> GetByReferenceId<TReturn>(Guid id);
        public Task<TReturn> Add<TReturn, TInput>(TInput obj);
        public Task<TReturn> Update<TReturn>(TReturn obj);
        public Task Delete(Guid id);
    }
}
