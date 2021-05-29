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
    public class UserBlockService: IUserBlockService
    {
        private readonly ICurrentRequestData currentRequestData;
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly IMemoryCache memoryCache;

        public UserBlockService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper, IMemoryCache memoryCache)
        {
            this.currentRequestData = currentRequestData;
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.memoryCache = memoryCache;
        }

        public async Task Block(Guid referenceId)
        {
            var userInfo = await getUser();
            var blockedUser = await unitOfWork.Repository<User>().GetByReferenceIdAsync(referenceId, false);

            if (blockedUser == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            if (userInfo.Id == blockedUser.Id)
                return;

            if (!userInfo.UserBlocks.Any(c => c.BlockedUserId == blockedUser.Id))
            {
                userInfo.UserBlocks.Add(new UserBlock
                {
                    UserId = userInfo.Id,
                    BlockedUserId = blockedUser.Id,
                });

                await unitOfWork.Repository<User>().UpdateAsync(userInfo);
                await unitOfWork.CompleteAsync();
            }

        }

        public async Task<List<UserBriefForReturn>> GetBlocks()
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            SearchCriteriaSpec<User> spec = new SearchCriteriaSpec<User>();
            spec.AddCriteria(c => c.Id == currentRequestData.UserId.Value);
            spec.AddInclude("UserBlocks.BlockedUser");
            spec.AddInclude("UserBlocks.BlockedUser.Business");
            spec.AddInclude("Business");

            var users = await unitOfWork.Repository<User>().SearchAsync(spec);
            var user = users.Result.FirstOrDefault();

            var forReturns = mapper.Map<List<UserBriefForReturn>>(user.UserBlocks.Select(c => c.BlockedUser));
            return forReturns;
        }

        public async Task Unblock(Guid referenceId)
        {
            var userInfo = await getUser();
            var blockedUser = await unitOfWork.Repository<User>().GetByReferenceIdAsync(referenceId, false);

            if (blockedUser == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            if (userInfo.UserBlocks.Any(c => c.BlockedUserId == blockedUser.Id))
            {

                userInfo.UserBlocks = userInfo.UserBlocks.Where(c => c.BlockedUserId != blockedUser.Id).ToList();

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
