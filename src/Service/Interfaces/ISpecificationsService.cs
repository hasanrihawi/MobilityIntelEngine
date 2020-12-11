using com.API.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface ISpecificationsService : IBaseService
    {
        public Task<SpecificationForReturn> Add(SpecificationForAdd objFoAdd, bool useCache = false);

    }
}
