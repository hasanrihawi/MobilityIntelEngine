
using com.API.Models.ReturnModel;
using com.API.Models.SearchModel;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface ICategoriesService
    {
        public Task<SearchResult<CategoryForReturn>> GetAll();
        public Task<CategoryForReturn> GetByReferenceId(Guid id);

    }
}
