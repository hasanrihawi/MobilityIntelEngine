using com.Service.Interfaces;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DevTestController : ControllerBase
    {
        private readonly IResourceService resourceService;

        public DevTestController(IResourceService resourceService)
        {
            this.resourceService = resourceService;
        }

        [HttpPost]
        [Authorize(Permissions.WriteSpecification)]
        public async Task<ActionResult<string>> Execute(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return Content("file not selected");


                var fileStream = file.OpenReadStream();
                var path = await resourceService.UploadProfileImage(fileStream);

                return Ok(path);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
