
using com.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IEditionsOverviewService
    {
        public Task<List<EditionOverviewForReturn>> GetByIds(string[] ids);
      
    }
}
