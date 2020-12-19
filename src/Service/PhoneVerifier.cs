using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.AppSettings;
using Microsoft.Extensions.Options;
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
            //try
            //{
                var verification = await VerificationResource.CreateAsync(
                    to: phoneNumber,
                    channel: "sms",
                    pathServiceSid: _twilioSettings.VerificationServiceSID
                );

                if (verification.Status == "pending")
                    return;
            //}
            //catch (Exception)
            //{
            //    ModelState.AddModelError("",
            //        "There was an error sending the verification code, please check the phone number is correct and try again");
            //}

            //throw new DetailedException(StringsConsts.Locations.InternalOperation, ErrorCodes.SmsVerificationFailed);
        }

        public async Task<bool> VerifyPhoneNumberAsync(string phoneNumber, string code)
        {
            var verification = await VerificationCheckResource.CreateAsync(
                    to: phoneNumber,
                    code: code,
                    pathServiceSid: _twilioSettings.VerificationServiceSID
                );
            if (verification.Status == "approved")
                return true;

            return false;
        }
    }
}