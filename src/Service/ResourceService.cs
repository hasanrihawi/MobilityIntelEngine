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

namespace com.Service
{
    public class ResourceService : IResourceService
    {
        private readonly IAmazonS3 s3Client;
        private readonly ICurrentRequestData currentRequestData;
        private readonly AppSettings appSettings;

        public ResourceService(IAmazonS3 s3Client, IOptions<AppSettings> options, ICurrentRequestData currentRequestData)
        {
            this.s3Client = s3Client;
            this.currentRequestData = currentRequestData;
            this.appSettings = options.Value;
        }

        public async Task<string> UploadProfileImage(Stream file)
        {
            string fileName = $"{Guid.NewGuid().ToString().ToLower()}.jpg";

            using Image image = Image.Load(file);
            using Stream stream = new MemoryStream();

            image.Mutate(x => x.Resize(400, 400));
            image.Save(stream, new JpegEncoder());
            var result = await upload(stream, $"{appSettings.ResourceSettings.Profile_Image}/{fileName}");

            return string.Empty;
        }

        private async Task<bool> upload(Stream file, string key)
        {
            PutObjectRequest putObjectRequest = new PutObjectRequest
            {
                BucketName = appSettings.ResourceSettings.S3Bucket,
                InputStream = file,
                Key = key,
            };

            PutObjectResponse response = await s3Client.PutObjectAsync(putObjectRequest);
            return response.HttpStatusCode == System.Net.HttpStatusCode.OK;
        }
    }
}
