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
            await resizeAndUpload(mStream, fullSizePath, profile_fullSize);

            ///Save Small Size Image
            var smallSizePath = $"{appSettings.ResourceSettings.Profile_Thumbnail}/{fileName}";
            using Stream mStream2 = new MemoryStream();
            originalFile.Position = 0;
            originalFile.CopyTo(mStream2);
            mStream2.Position = 0;
            await resizeAndUpload(mStream2, smallSizePath, profile_smallSize);

            return $"{appSettings.ResourceSettings.Resource_Domain}{smallSizePath}";
        }



        private async Task resizeAndUpload(Stream file, string key, int size)
        {
            using Image image = Image.Load(file);
            using Stream fullStream = new MemoryStream();

            var encoder = new JpegEncoder();

            if (image.Width > size)
            {
                var resizeOptions = new ResizeOptions
                {
                    Size = new Size(size, size),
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
