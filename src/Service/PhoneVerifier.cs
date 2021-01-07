using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.AppSettings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;
using Twilio.Rest.Verify.V2.Service;

namespace com.Service
{
    public class PhoneVerifier : IPhoneVerifier
    {
        private readonly TwilioSettings _twilioSettings;

        public PhoneVerifier(IOptions<AppSettings> appSettings)
        {
            _twilioSettings = appSettings.Value.TwilioSettings;
        }

        public async Task SendPhoneVerificationAsync(string phoneNumber)
        {
            try
            {
                var verification = await VerificationResource.CreateAsync(
                    to: phoneNumber,
                    channel: "sms",
                    pathServiceSid: _twilioSettings.VerificationServiceSID
                );

                if (verification.Status == "pending")
                    return;
            }
            catch (Exception)
            {
                //throw new DetailedException(StringsConsts.Locations.InternalOperation, ErrorCodes.SmsVerificationFailed);
            }

            //throw new DetailedException(StringsConsts.Locations.InternalOperation, ErrorCodes.SmsVerificationFailed);
        }

        public async Task<bool> VerifyPhoneNumberAsync(string phoneNumber, string code)
        {
            try
            {
                var verification = await VerificationCheckResource.CreateAsync(
                    to: phoneNumber,
                    code: code,
                    pathServiceSid: _twilioSettings.VerificationServiceSID
                );
                if (verification.Status == "approved")
                    return true;
            }
            catch (Exception ex)
            {
                this.Log().LogError(ex, $"VerifyPhoneNumberAsync caught exception.");
            }

            return false;
        }
    }
}