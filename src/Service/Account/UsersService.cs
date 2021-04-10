using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace com.Service
{
    public class UsersService : BaseService<User>, IUsersService
    {
        private readonly IPhoneVerifier phoneVerifier;
        private readonly IResourceService resourceService;

        public UsersService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper, IPhoneVerifier phoneVerifier, IResourceService resourceService)
            : base(currentRequestData, unitOfWork, mapper)
        {
            this.phoneVerifier = phoneVerifier;
            this.resourceService = resourceService;
        }

        public async Task<UserForReturn> Add(UserForAdd objFoAdd)
        {
            var entity = mapper.Map<User>(objFoAdd);

            var existUser = await getUserByExternalReferenceId(objFoAdd.ExternalReferenceId);
            if (existUser != null)
                return mapper.Map<UserForReturn>(existUser);

            var result = await unitOfWork.Repository<User>().AddAsync(entity);
            await unitOfWork.CompleteAsync();

            var entityToAdd = new WatchList
            {
                UserId = result.Id
            };
            await unitOfWork.Repository<WatchList>().AddAsync(entityToAdd);

            await unitOfWork.CompleteAsync();
            return mapper.Map<UserForReturn>(result);
        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<User>();
            spec.AddInclude(x => x.Business);
            if (searchCriteria?.UserName != null)
                spec.AddCriteria(x => x.UserName == searchCriteria.UserName);
            if (searchCriteria?.Email != null)
                spec.AddCriteria(x => x.Email == searchCriteria.Email);
            if (searchCriteria?.BusinessName != null)
                spec.AddCriteria(x => x.Business.Name == searchCriteria.BusinessName);
            if (searchCriteria?.ExternalReferenceId != null)
                spec.AddCriteria(x => x.ExternalReferenceId == searchCriteria.ExternalReferenceId);

            var result = await unitOfWork.Repository<User>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }

        public async Task<UserForReturn> Get()
        {
            var existUser = await getCurrentUser();
            return mapper.Map<UserForReturn>(existUser);
        }

        public async Task<List<string>> GetMobilityUsers()
        {
            var spec = new SearchCriteriaSpec<User>();
            spec.AddInclude(x => x.Business);
            spec.AddCriteria(x => x.Email.Contains("@mobilityintel.com"));
            var result = await unitOfWork.Repository<User>().SearchAsync(spec);
            return result.Result.Select(x => x.FullName).ToList();
        }

        public async Task<UserForReturn> InitialProfile(InitialUserProfileForUpdate model)
        {
            if (currentRequestData.UserReferenceId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.NoUserIdFound);

            var originalEntity = await getCurrentUser();
            if (originalEntity == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.UserNotRegistered);

            originalEntity.FullName = model.FullName;
            originalEntity.PhoneNumber = model.PhoneNumber;

            if (originalEntity.Business == null)
                originalEntity.Business = new Business();

            originalEntity.Business.Name = model.BusinessName;

            var result = await unitOfWork.Repository<User>().UpdateAsync(originalEntity);
            await unitOfWork.CompleteAsync();

            await phoneVerifier.SendPhoneVerificationAsync(model.PhoneNumber);

            return mapper.Map<UserForReturn>(result);
        }

        public async Task ResendCode()
        {
            var originalEntity = await getCurrentUser();
            await phoneVerifier.SendPhoneVerificationAsync(originalEntity.PhoneNumber);
        }

        public async Task<UserProfileForReturn> UpdateProfile(UserProfileForUpdate model)
        {
            var originalEntity = await getCurrentUser();
            if (originalEntity == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.UserNotRegistered);

            originalEntity.FullName = model.FullName;
            originalEntity.Email = model.Email;

            if (originalEntity.Business == null)
                originalEntity.Business = new Business();

            mapper.Map(model, originalEntity.Business);

            var result = await unitOfWork.Repository<User>().UpdateAsync(originalEntity);
            await unitOfWork.CompleteAsync();

            return mapper.Map<UserProfileForReturn>(result);
        }

        public async Task<UserProfileForReturn> GetProfile()
        {

            var originalEntity = await getCurrentUser();
            if (originalEntity == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.UserNotRegistered);

            return mapper.Map<UserProfileForReturn>(originalEntity);

        }

        public async Task<UserProfileForReturn> UpdateProfileImage(Stream file)
        {
            if (currentRequestData.UserReferenceId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.NoUserIdFound);

            var originalEntity = await getCurrentUser();
            if (originalEntity == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.UserNotRegistered);

            var filePath = await resourceService.UploadProfileImage(file);
            originalEntity.ImageUrl = filePath;

            var result = await unitOfWork.Repository<User>().UpdateAsync(originalEntity);
            await unitOfWork.CompleteAsync();

            UserProfileForReturn forReturn = mapper.Map<UserProfileForReturn>(result);

            return forReturn;
        }


        public async Task<UserForUpdate> UpdateUserAndSendVerifySms(UserForUpdate userForUpdate)
        {
            await phoneVerifier.SendPhoneVerificationAsync(userForUpdate.PhoneNumber);
            var originalEntity = await unitOfWork.Repository<User>().GetByReferenceIdAsync(currentRequestData.UserReferenceId.Value, false);
            var finalEntity = mapper.Map(userForUpdate, originalEntity);
            var result = await unitOfWork.Repository<User>().UpdateAsync(finalEntity);
            await unitOfWork.CompleteAsync();

            return mapper.Map<UserForUpdate>(result);
        }

        public async Task<bool> VerifyUserPhoneNumber(string code)
        {
            var userToUpdate = await unitOfWork.Repository<User>().GetByReferenceIdAsync(currentRequestData.UserReferenceId.Value, false);
            var isPhoneVerified = await phoneVerifier.VerifyPhoneNumberAsync(userToUpdate.PhoneNumber, code);
            if (isPhoneVerified)
            {
                userToUpdate.PhoneNumberVerified = true;
                await unitOfWork.Repository<User>().UpdateAsync(userToUpdate);
                await unitOfWork.CompleteAsync();
                return true;
            }
            return false;
        }


        private async Task<User> getCurrentUser()
        {
            if (currentRequestData.UserReferenceId == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.NoUserIdFound);

            var spec = new SearchCriteriaSpec<User>();
            spec.AddInclude(x => x.Business);
            spec.AddCriteria(x => x.ReferenceId == currentRequestData.UserReferenceId.Value);
            var result = await unitOfWork.Repository<User>().SearchAsync(spec);

            var user = result.Result.FirstOrDefault();

            if (user == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.UserNotRegistered);

            return user;
        }

        private async Task<User> getUserByExternalReferenceId(string externalReferenceId)
        {
            var spec = new SearchCriteriaSpec<User>();
            spec.AddInclude(x => x.Business);
            spec.AddCriteria(x => x.ExternalReferenceId == externalReferenceId);
            var result = await unitOfWork.Repository<User>().SearchAsync(spec);

            var user = result.Result.FirstOrDefault();

            if (user == null)
                throw new DetailedException(StringsConsts.Locations.Authorization, ErrorCodes.UserNotRegistered);

            return user;
        }

    }
}