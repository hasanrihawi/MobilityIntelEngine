using Microsoft.AspNetCore.Http;

namespace com.API.Models
{
    public class ResourceForAdd
    {
        public IFormFile File { get; set; }
        public IFormFile Thumb { get; set; }
    }
}
