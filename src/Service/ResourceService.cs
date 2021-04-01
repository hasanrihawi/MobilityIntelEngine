using Amazon.S3;
using Amazon.S3.Model;
using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.AppSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using SixLabors.ImageSharp;
using Image = SixLabors.ImageSharp.Image;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats;
using Microsoft.AspNetCore.Http;
using com.API.Models;
using System.Linq;

namespace com.Service
{
    public class ResourceService : IResourceService
    {
        private readonly IAmazonS3 s3Client;
        private readonly ICurrentRequestData currentRequestData;
        private readonly AppSettings appSettings;
        private readonly int profile_fullSize = 400;
        private readonly int profile_smallSize = 128;

        public ResourceService(IAmazonS3 s3Client, IOptions<AppSettings> options, ICurrentRequestData currentRequestData)
        {
            this.s3Client = s3Client;
            this.currentRequestData = currentRequestData;
            this.appSettings = options.Value;
        }

        public async Task<string> UploadProfileImage(Stream originalFile)
        {
            string fileName = $"{Guid.NewGuid().ToString().ToLower()}.jpg";

            ///Save Full Size Image
            using Stream mStream = new MemoryStream();
            originalFile.CopyTo(mStream);
            mStream.Position = 0;
            var fullSizePath = $"{appSettings.ResourceSettings.Profile_Image}/{fileName}";
            await resizeAndUpload(mStream, fullSizePath, profile_fullSize, profile_fullSize);

            ///Save Small Size Image
            var smallSizePath = $"{appSettings.ResourceSettings.Profile_Thumbnail}/{fileName}";
            using Stream mStream2 = new MemoryStream();
            originalFile.Position = 0;
            originalFile.CopyTo(mStream2);
            mStream2.Position = 0;
            await resizeAndUpload(mStream2, smallSizePath, profile_smallSize, profile_smallSize);

            return $"{appSettings.ResourceSettings.Resource_Domain}{smallSizePath}";
        }

        public async Task<AttachmentForReturn> UploadResourceFile(ResourceForAdd resourceForAdd, Guid? userReferenceId)
        {
            //if (!resourceForAdd.File.ContentType.Contains("image/") && !resourceForAdd.File.ContentType.Contains("video/") && !resourceForAdd.File.ContentType.Contains("application/octet-stream"))
            //    throw new DetailedException(StringsConsts.Locations.ContentType, ErrorCodes.FieldNotProvided);

            var fileStream = resourceForAdd.File.OpenReadStream();
            string fileNameBase = $"{userReferenceId}/{DateTime.UtcNow.Year}{DateTime.UtcNow.Month}{DateTime.UtcNow.Day}_{Guid.NewGuid().ToString().Replace("-", string.Empty).ToLower()}";

            FileType fileType = GetFileType(resourceForAdd);
            string fileExstension = resourceForAdd.File.FileName.Split('.')[1];

            string originalFileName = fileNameBase + $".{fileExstension}";
            using Stream mStream = new MemoryStream();
            fileStream.CopyTo(mStream);
            mStream.Position = 0;
            await uploadToS3(mStream, originalFileName);

            string thumbUrl = string.Empty;
            if (fileType == FileType.Image)
            {
                string resizedFileName = fileNameBase + $"_thumb.{fileExstension}";
                thumbUrl = resizedFileName;
                using Stream mStream2 = new MemoryStream();
                fileStream.Position = 0;
                fileStream.CopyTo(mStream2);
                mStream2.Position = 0;
                await resizeAndUpload(mStream2, resizedFileName, 470, 0);
            }
            else
            {
                if (resourceForAdd.Thumb != null)
                {
                    var thumbStream = resourceForAdd.Thumb.OpenReadStream();
                    string thumbExstension = resourceForAdd.Thumb.FileName.Split('.')[1];
                    string thumbName = fileNameBase + $"_thumb.{thumbExstension}";
                    thumbUrl = thumbName;
                    await uploadToS3(thumbStream, thumbName);
                }
            }

            return new AttachmentForReturn()
            {
                Type = fileType,
                Url = $"{appSettings.ResourceSettings.Resource_Domain}{originalFileName}",
                ThumbUrl = !string.IsNullOrEmpty(thumbUrl) ? $"{appSettings.ResourceSettings.Resource_Domain}{thumbUrl}" : string.Empty,
            };
        }

        private static FileType GetFileType(ResourceForAdd resourceForAdd)
        {
            var fileExtension = resourceForAdd.File.FileName.Split('.')[1].ToLower();
            if (new[] { "JPG", "PNG", "GIF", "WEBP", "TIFF", "BMP" }.Any(ext => fileExtension.Contains(ext.ToLower())))
                    return FileType.Image;
            else if(new[] { "WEBM", "MPG", "MP2", "MPEG", "MPE", "MPV","MP4", "M4P", "M4V","AVI", "WMV","MOV", "QT","FLV", "SWF" }.Any(ext => fileExtension.Contains(ext.ToLower())))
                return FileType.Video;
            else
                throw new DetailedException(StringsConsts.Locations.ContentType, ErrorCodes.FieldNotProvided);
        }

        private async Task resizeAndUpload(Stream file, string key, int width, int height)
        {
            using Image image = Image.Load(file);
            using Stream fullStream = new MemoryStream();

            var encoder = new JpegEncoder();

            if (image.Width > width)
            {
                var resizeOptions = new ResizeOptions
                {
                    Size = new Size(width, height),
                    Mode = ResizeMode.Crop
                };

                image.Mutate(x => x.Resize(resizeOptions));
                image.Save(fullStream, encoder);
                await uploadToS3(fullStream, key);
            }
            else
                await uploadToS3(file, key);

        }

        private async Task uploadToS3(Stream file, string key)
        {
            PutObjectRequest putObjectRequest = new PutObjectRequest
            {
                BucketName = appSettings.ResourceSettings.S3Bucket,
                InputStream = file,
                Key = key,
            };

            await s3Client.PutObjectAsync(putObjectRequest);
        }
    }
}
