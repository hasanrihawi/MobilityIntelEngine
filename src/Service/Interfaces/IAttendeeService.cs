
using com.API.Models;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IAttendeeService : IBaseService
    {
        Task<AttendeeInfoForReturn> Add(AttendeeInfoForAdd objFoAdd);
    }
}
