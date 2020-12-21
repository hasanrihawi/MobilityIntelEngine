using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IMailer
    {
        Task SendEmailAsync(string email, string subject, string body, IFormFile file = null);
    }
}
