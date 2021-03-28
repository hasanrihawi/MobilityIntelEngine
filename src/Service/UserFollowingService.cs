using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.Service
{
    public class UserFollowingService : IUserFollowingService
    {
        private readonly ICurrentRequestData currentRequestData;
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public UserFollowingService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.currentRequestData = currentRequestData;
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task Follow(Guid referenceId)
        {
            var userInfo = await getUser();
            var follows = await unitOfWork.Repository<User>().GetByReferenceIdAsync(referenceId, false);

            if (follows == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            if (!userInfo.Followings.Any(c => c.FollowingId == follows.Id))
            {
                userInfo.Followings.Add(new UserFollowing
                {
                    UserId = userInfo.Id,
                    FollowingId = follows.Id,
                });

                await unitOfWork.Repository<User>().UpdateAsync(userInfo);

                await unitOfWork.CompleteAsync();
            }
        }

        public async Task<List<UserForReturn>> GetFollowers()
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            SearchCriteriaSpec<User> spec = new SearchCriteriaSpec<User>();
            spec.AddCriteria(c => c.Id == currentRequestData.UserId.Value);
            spec.AddInclude("Followers.User");

            var users = await unitOfWork.Repository<User>().SearchAsync(spec);
            var user = users.Result.FirstOrDefault();

            var forReturns = mapper.Map<List<UserForReturn>>(user.Followers.Select(c => c.User));


            return forReturns;


        }

        public async Task<List<UserForReturn>> GetFollowings()
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            SearchCriteriaSpec<User> spec = new SearchCriteriaSpec<User>();
            spec.AddCriteria(c => c.Id == currentRequestData.UserId.Value);
            spec.AddInclude("Followings.Following");

            var users = await unitOfWork.Repository<User>().SearchAsync(spec);
            var user = users.Result.FirstOrDefault();

            var forReturns = mapper.Map<List<UserForReturn>>(user.Followings.Select(c => c.Following));


            return forReturns;
        }

        public async Task Unfollow(Guid referenceId)
        {
            var userInfo = await getUser();
            var follows = await unitOfWork.Repository<User>().GetByReferenceIdAsync(referenceId, false);

            if (follows == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            if (userInfo.Followings.Any(c => c.FollowingId == follows.Id))
            {

                userInfo.Followings = userInfo.Followings.Where(c => c.FollowingId != follows.Id).ToList();

                await unitOfWork.Repository<User>().UpdateAsync(userInfo);

                await unitOfWork.CompleteAsync();
            }
        }

        private async Task<User> getUser()
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            return await unitOfWork.Repository<User>().GetByIdAsync(currentRequestData.UserId.Value);
        }

    }
}
