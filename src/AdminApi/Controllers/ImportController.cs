using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using com.API.Models.ReturnModel;
using com.Service.Interfaces;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AdminApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImportController : ControllerBase
    {
        private readonly IImportService importService;

        public ImportController(IImportService importService)
        {
            this.importService = importService;
        }

        [HttpPost]
        [Authorize(Permissions.WriteSpecification)]
        public async Task<ActionResult<ImportForReturn>> Execute(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return Content("file not selected");


                var fileStream = file.OpenReadStream();
                var fileName = Path.GetFileNameWithoutExtension(file.FileName);
                fileName = fileName.Split('_')[0];
                var result = await importService.Import(fileStream, fileName);

                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}