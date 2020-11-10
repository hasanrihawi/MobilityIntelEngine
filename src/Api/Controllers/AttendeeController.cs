using System.Threading.Tasks;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendeeController : ControllerBase
    {
        private readonly IAttendeeService attendeeService;

        public AttendeeController(IAttendeeService attendeeService)
        {
            this.attendeeService = attendeeService;
        }

        // Put api/AttendeeInfo
        [HttpPut]
        public async Task<ActionResult<AttendeeInfoForReturn>> Add(AttendeeInfoForAdd AttendeeInfoForAdd)
        {
            return await attendeeService.Add(AttendeeInfoForAdd);
        }

        // GET: api/AttendeeInfos
        [HttpGet]
        public async Task<ActionResult<SearchResult<AttendeeInfoForReturn>>> Get([FromQuery] string token)
        {
            if (token!= "f8a561df001149baa7000e56924faf11")
                return NotFound();
            return await attendeeService.Find<AttendeeInfoForReturn>();
        }

    }
}
