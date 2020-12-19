using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IPhoneVerifier
    {
        Task SendPhoneVerificationAsync(string phoneNumber);
        Task<bool> VerifyPhoneNumberAsync(string phoneNumber, string code);
    }
}
