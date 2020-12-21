using System.Collections.Generic;
using System.Threading.Tasks;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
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

        // Put: api/Users
        [HttpPut]
        [Authorize(Permissions.WriteUser)]
        public async Task<ActionResult<UserForUpdate>> UpdateUser(UserForUpdate userForUpdate, [FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await usersService.Update(userForUpdate);
        }

        // GET: api/Users
        [HttpGet]
        [Authorize(Permissions.GetUser)]
        public async Task<ActionResult<UserForReturn>> GetUser([FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await usersService.Get();
        }

        // GET: api/Users
        [HttpGet("MobilityUsers")]
        [Authorize(Permissions.GetUser)]
        public async Task<ActionResult<List<string>>> GetMobilityUsers([FromHeader] string authorization)
        {
            currentRequestData.Set(authorization);
            return await usersService.GetMobilityUsers();
        }

    }
}