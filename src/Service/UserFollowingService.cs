using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Microsoft.Extensions.Caching.Memory;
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
        private readonly IMemoryCache memoryCache;
        private readonly INotificationService notificationService;

        public UserFollowingService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper, IMemoryCache memoryCache, INotificationService notificationService)
        {
            this.currentRequestData = currentRequestData;
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.memoryCache = memoryCache;
            this.notificationService = notificationService;
        }

        public async Task Follow(Guid referenceId)
        {
            var userInfo = await getUser();
            var follows = await unitOfWork.Repository<User>().GetByReferenceIdAsync(referenceId, false);

            if (follows == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            if (userInfo.Id == follows.Id)
                return;

            if (!userInfo.Followings.Any(c => c.FollowingId == follows.Id))
            {
                userInfo.Followings.Add(new UserFollowing
                {
                    UserId = userInfo.Id,
                    FollowingId = follows.Id,
                });

                await unitOfWork.Repository<User>().UpdateAsync(userInfo);
                await updateSummary(userInfo.Id, userInfo.Followings.Count, userInfo.Followers.Count);

                follows = await unitOfWork.Repository<User>().GetByReferenceIdAsync(referenceId, true);
                await updateSummary(follows.Id, follows.Followings.Count, follows.Followers.Count);
                await unitOfWork.CompleteAsync();

                _ = notificationService.SendNotification(currentRequestData.Authorization, new NotificationInfo()
                {
                    ListUser = new List<string>
                    {
                        referenceId.ToString()
                    },
                    Message = $"{userInfo.FullName} started following you"
                });
            }
        }

        public async Task<List<UserBriefForReturn>> GetFollowers()
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            SearchCriteriaSpec<User> spec = new SearchCriteriaSpec<User>();
            spec.AddCriteria(c => c.Id == currentRequestData.UserId.Value);
            spec.AddInclude("Followers.User");
            spec.AddInclude("Business");
            spec.AddInclude("Followers.User.Business");

            var users = await unitOfWork.Repository<User>().SearchAsync(spec);
            var user = users.Result.FirstOrDefault();

            var forReturns = mapper.Map<List<UserBriefForReturn>>(user.Followers.Select(c => c.User));
            return forReturns;
        }

        public async Task<List<UserBriefForReturn>> GetFollowings()
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            SearchCriteriaSpec<User> spec = new SearchCriteriaSpec<User>();
            spec.AddCriteria(c => c.Id == currentRequestData.UserId.Value);
            spec.AddInclude("Followings.Following");
            spec.AddInclude("Business");
            spec.AddInclude("Followings.Following.Business");

            var users = await unitOfWork.Repository<User>().SearchAsync(spec);
            var user = users.Result.FirstOrDefault();

            var forReturns = mapper.Map<List<UserBriefForReturn>>(user.Followings.Select(c => c.Following));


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
                await updateSummary(userInfo.Id, userInfo.Followings.Count, userInfo.Followers.Count);

                follows = await unitOfWork.Repository<User>().GetByReferenceIdAsync(referenceId, true);
                await updateSummary(follows.Id, follows.Followings.Count, follows.Followers.Count);
                await unitOfWork.CompleteAsync();
            }
        }


        public async Task<List<UserBriefForReturn>> GetFollowings(string search)
        {
            List<UserBriefForReturn> cachedUsers = await memoryCache.GetOrCreate(nameof(UserFollowingService) + " Users", async entry =>
              {
                  entry.SetAbsoluteExpiration(TimeSpan.FromHours(1));

                  SearchCriteriaSpec<User> spec = new SearchCriteriaSpec<User>();
                  spec.AddInclude("Business");
                  spec.ApplyPaging(0, 10000);

                  var users = await unitOfWork.Repository<User>().SearchAsync(spec);

                  var forReturns = mapper.Map<List<UserBriefForReturn>>(users.Result);

                  return forReturns;
              });

            List<UserBriefForReturn> result;

            if (!string.IsNullOrWhiteSpace(search))
                result = cachedUsers.Where(c => c.FullName.ToLower().StartsWith(search?.ToLower())).Take(5).ToList();
            else
                result = cachedUsers.Take(6).ToList();

            return result;
        }

        private async Task<User> getUser()
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            return await unitOfWork.Repository<User>().GetByIdAsync(currentRequestData.UserId.Value);
        }

        private async Task updateSummary(long userId, int following, int followers)
        {
            var socialSummary = await unitOfWork.Repository<SocialSummary>().FirstOrDefaultAsync(c => c.UserId == userId);
            if (socialSummary == null)
            {
                socialSummary = await unitOfWork.Repository<SocialSummary>().AddAsync(new SocialSummary()
                {
                    UserId = userId,
                    FollowersCount = followers,
                    FollowingCount = following
                });
            }
            else
            {
                socialSummary.FollowingCount = following;
                socialSummary.FollowersCount = followers;
                await unitOfWork.Repository<SocialSummary>().UpdateAsync(socialSummary);
            }
        }
    }
}
