using System;
using System.Collections.Generic;
using System.Text;

namespace com.Shared.Core.AppSettings
{
    public class ResourceSettings
    {
        public ResourceSettings()
        {

        }

        public string S3Bucket { get; set; }
        public string Profile_Image { get; set; }
        public string Profile_Thumbnail { get; set; }

        public string Resource_Domain { get; set; }
    }
}
