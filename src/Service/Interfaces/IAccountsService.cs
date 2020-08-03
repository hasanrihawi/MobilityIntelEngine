using com.API.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IAccountsService : IBaseService
    {
        public Task<UserForReturn> Add(UserForAdd objFoAdd);

    }
}
