using com.API.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IUsersService : IBaseService
    {
        Task<UserForReturn> Add(UserForAdd objFoAdd);
        
        Task<UserForReturn> InitialProfile(InitialUserProfileForUpdate initialUserProfileForUpdate);
        Task<UserForReturn> UpdateProfile(UserProfileForUpdate userProfileForUpdate);

        Task<UserProfileForReturn> GetProfile();
        Task<UserForReturn> Get();
        Task<UserForUpdate> UpdateUserAndSendVerifySms(UserForUpdate userForUpdate);
        Task<bool> VerifyUserPhoneNumber(string code);
        Task<List<string>> GetMobilityUsers();

        Task ResendCode();
    }
}
