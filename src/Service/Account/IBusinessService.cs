using com.API.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IBusinessService : IBaseService
    {
        Task<BusinessForReturn> Add(BusinessForAdd objFoAdd);
        Task<BusinessForReturn> Get();
        Task<BusinessForReturn> GetByName(string name);
    }
}
