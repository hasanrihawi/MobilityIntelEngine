
using com.API.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IEditionDailyService
    {
        public Task<EditionDailyForReturn> GetByIds(Guid[] ids);
        
    }
}
