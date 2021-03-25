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

        [HttpPut]
        [DisableRequestSizeLimit]
        [Authorize(ConfigurationConsts.AuthorizationPolicy)]
        public async Task<ActionResult<AttachmentForReturn>> Profile([FromForm]ResourceForAdd resourceForAdd, [FromHeader] string authorization)
        {
            if (resourceForAdd.File == null || resourceForAdd.File.Length == 0)
                return BadRequest("file not selected");
            //if (!file.ContentType.Contains("image/") && !file.ContentType.Contains("video/"))
            //    return BadRequest("un supported file type");

            currentRequestData.Set(authorization);

            //var fileStream = file.OpenReadStream();
            return await resourceService.UploadResourceFile(resourceForAdd, currentRequestData.UserReferenceId);
        }

    }
}
