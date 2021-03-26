using com.API.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IResourceService
    {
        Task<string> UploadProfileImage(Stream file);
        Task<AttachmentForReturn> UploadResourceFile(ResourceForAdd resourceForAdd, Guid? userReferenceId);
    }
}
