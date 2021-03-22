using System.Threading.Tasks;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResourcesController : ControllerBase
    {
        private readonly ICurrentRequestData currentRequestData;
        private readonly IResourceService resourceService;

        public ResourcesController(IResourceService resourceService, ICurrentRequestData currentRequestData)
        {
            this.resourceService = resourceService;
            this.currentRequestData = currentRequestData;
        }

        [HttpPost("Profile/Image")]
        [Authorize(ConfigurationConsts.AuthorizationPolicy)]
        public async Task<ActionResult<AttachmentForReturn>> Profile(IFormFile file, [FromHeader] string authorization)
        {
            if (file == null || file.Length == 0)
                return BadRequest("file not selected");
            //if (!file.ContentType.Contains("image/") && !file.ContentType.Contains("video/"))
            //    return BadRequest("un supported file type");

            currentRequestData.Set(authorization);

            //var fileStream = file.OpenReadStream();
            return await resourceService.UploadResourceFile(file, currentRequestData.UserReferenceId);
        }

    }
}
