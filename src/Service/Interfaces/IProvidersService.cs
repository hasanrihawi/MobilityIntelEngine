using com.API.Models;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IProvidersService : IBaseService
    {
        Task<SearchResult<Provider>> GetAll();
    }
}
