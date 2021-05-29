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
    public class SocialSummaryService : ISocialSummaryService
    {
        private readonly ICurrentRequestData currentRequestData;
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public SocialSummaryService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.currentRequestData = currentRequestData;
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<SocialSummaryForReturn> GetSocialSummary()
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            SearchCriteriaSpec<SocialSummary> spec = new SearchCriteriaSpec<SocialSummary>();
            spec.AddCriteria(c => c.UserId == currentRequestData.UserId.Value);
            spec.AddInclude("User.Business");

            var list = await unitOfWork.Repository<SocialSummary>().SearchAsync(spec);

            if (list.Result.Any())
            {
                var summary = list.Result.FirstOrDefault();
                return mapper.Map<SocialSummaryForReturn>(summary);
            }
            else
            {
                var user = await getUser(currentRequestData.UserReferenceId.Value);
                return new SocialSummaryForReturn()
                {
                    User = mapper.Map<UserBriefForReturn>(user)
                };
            }

        }

        public async Task<SocialSummaryForReturn> GetSocialSummary(Guid referenceId)
        {
            if (currentRequestData == null || currentRequestData.UserId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided);

            var user = await getUser(referenceId);

            SearchCriteriaSpec<SocialSummary> spec = new SearchCriteriaSpec<SocialSummary>();
            spec.AddCriteria(c => c.UserId == user.Id);
            spec.AddInclude(c => c.User.Followers.Where(u => u.UserId == currentRequestData.UserId.Value));
            spec.AddInclude("User.Business");

            var list = await unitOfWork.Repository<SocialSummary>().SearchAsync(spec);

            if (list.Result.Any())
            {
                var summary = list.Result.FirstOrDefault();
                var summaryForReturn = mapper.Map<SocialSummaryForReturn>(summary);
                summaryForReturn.FollowedByMe = summary.User.Followers.Any();

                var currentUser = await unitOfWork.Repository<User>().GetByIdAsync(currentRequestData.UserId.Value);
                summaryForReturn.BlockByMe = currentUser.UserBlocks.Any(x => x.BlockedUserId == user.Id);

                return summaryForReturn;
            }
            else
            {
                return new SocialSummaryForReturn()
                {
                    User = mapper.Map<UserBriefForReturn>(user)
                };
            }

            
        }

        private async Task<User> getUser(Guid referenceId)
        {
            if (currentRequestData.UserReferenceId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.NoUserIdFound);


            var spec = new SearchCriteriaSpec<User>();
            spec.AddInclude(x => x.Business);
            spec.AddCriteria(x => x.ReferenceId == referenceId);
            var result = await unitOfWork.Repository<User>().SearchAsync(spec);

            var user = result.Result.FirstOrDefault();

            if (user == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            return user;
        }
    }
}
