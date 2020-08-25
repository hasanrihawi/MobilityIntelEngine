
using com.API.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IEditionHourlyService : IBaseService
    {
        public Task<List<EditionHourlyForReturn>> GetByIds(Guid[] editionReferenceIds, HourlyTimeFrameEnum timeFrameCriteria);
        
    }
}
