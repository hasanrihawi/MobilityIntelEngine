using com.API.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IUserFollowingService
    {
        Task<List<UserBriefForReturn>> GetFollowings();
        Task<List<UserBriefForReturn>> GetFollowings(string search);

        
        Task<List<UserBriefForReturn>> GetFollowers();


        Task Follow(Guid referenceId);

        Task Unfollow(Guid referenceId);
    }
}
