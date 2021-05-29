using com.API.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IUserBlockService
    {
        Task Block(Guid referenceId);

        Task Unblock(Guid referenceId);

        Task<List<UserBriefForReturn>> GetBlocks();
    }
}
