using System;
using System.IO;

namespace com.Shared.Core
{


    
        public static class Image
        {
            public static byte[] ToByteArray(this Stream input)
            {
                byte[] buffer = new byte[16 * 1024];
                using (MemoryStream ms = new MemoryStream())
                {
                    input.CopyTo(ms);
                    return ms.ToArray();
                }
            }

            public static string ToBase64String(this Stream input)
            {
                input.Position = 0;
                var byteInput = ToByteArray(input);
                return Convert.ToBase64String(byteInput);
            }
        }
     
}
