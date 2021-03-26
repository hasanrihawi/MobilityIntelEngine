using System.Threading.Tasks;
using com.API.Models;
using com.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LandingPageController : ControllerBase
    {
        private readonly ILandingPageService landingPageService;

        public LandingPageController(ILandingPageService landingPageService)
        {
            this.landingPageService = landingPageService;
        }


        [HttpPost("Contact")]
        public async Task<ActionResult> Contact(ContactMessageForAdd contactMessageForAdd)
        {
            await landingPageService.SendMessageByEmail(contactMessageForAdd);
            return Ok();
        }

        [HttpPost("ApplyJob")]
        public async Task<ActionResult> ApplyJob([FromForm]ApplyJobForAdd applyJobForAdd)
        {
            await landingPageService.SendApplyJobByEmail(applyJobForAdd);
            await landingPageService.ResponseOnSubmitting(applyJobForAdd);

            return Ok();
        }
    }
}