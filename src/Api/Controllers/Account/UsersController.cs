using System.Threading.Tasks;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService usersService;
        private readonly ICurrentRequestData currentRequestData;

        public UsersController(IUsersService usersService, ICurrentRequestData currentRequestData)
        {
            this.usersService = usersService;
            this.currentRequestData = currentRequestData;
        }

        // Post: api/Users
        [HttpPost]
        public async Task<ActionResult<UserForReturn>> AddUser(UserForAdd userForAdd)
        {
            if (string.IsNullOrWhiteSpace(userForAdd.Code) || userForAdd.Code != "nTSuKsKuj45n8jGHBeMUMn8v")
                return BadRequest();

            return await usersService.Add(userForAdd);
        }

        [HttpPost("Profile")]
        [Authorize(ConfigurationConsts.AuthorizationPolicy)]
        public async Task<ActionResult<UserForReturn>> Profile(InitialUserProfileForUpdate initialUserProfileForUpdate, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await usersService.InitialProfile(initialUserProfileForUpdate);
        }

        [HttpPut("Profile")]
        [Authorize(ConfigurationConsts.AuthorizationPolicy)]
        public async Task<ActionResult<UserProfileForReturn>> Profile(UserProfileForUpdate userProfileForUpdate, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await usersService.UpdateProfile(userProfileForUpdate);
        }

        [HttpGet("Profile")]
        [Authorize(ConfigurationConsts.AuthorizationPolicy)]
        public async Task<ActionResult<UserProfileForReturn>> Profile([FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await usersService.GetProfile();
        }


        [HttpPost("Profile/Image")]
        [Authorize(ConfigurationConsts.AuthorizationPolicy)]
        public async Task<ActionResult<UserProfileForReturn>> Profile(IFormFile file, [FromHeader] string authorization)
        {
            if (file == null || file.Length == 0)
                return BadRequest("file not selected");

            currentRequestData.Set(authorization);
            
            var fileStream = file.OpenReadStream();
            return await usersService.UpdateProfileImage(fileStream);
        }


        [HttpPost("ResendCode")]
        [Authorize(ConfigurationConsts.AuthorizationPolicy)]
        public async Task ResendCode( [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            await usersService.ResendCode();
        }

        // Put: api/Users
        [HttpPut]
        [Authorize(ConfigurationConsts.AuthorizationPolicy)]
        public async Task<ActionResult<UserForUpdate>> UpdateUser(UserForUpdate userForUpdate, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await usersService.UpdateUserAndSendVerifySms(userForUpdate);
        }

        // Put: api/Users
        [HttpPut("VerifyPhoneNumber")]
        [Authorize(ConfigurationConsts.AuthorizationPolicy)]
        public async Task<ActionResult<bool>> VerifyUserPhoneNumber(string code, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await usersService.VerifyUserPhoneNumber(code);
        }

        // GET: api/Users
        [HttpGet]
        [Authorize(ConfigurationConsts.AuthorizationPolicy)]
        public async Task<ActionResult<UserForReturn>> GetUser([FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await usersService.Get();
        }

    }
}
