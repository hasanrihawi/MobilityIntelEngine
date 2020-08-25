
using com.API.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IEditionDailyService : IBaseService
    {
        public Task<List<EditionDailyForReturn>> GetByIds(Guid[] editionReferenceIds, DailyTimeFrameEnum timeFrameCriteria);
        
    }
}
