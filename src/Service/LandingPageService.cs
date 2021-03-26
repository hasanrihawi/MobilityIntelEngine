using com.API.Models;
using com.Service.Interfaces;
using com.Service.Properties;
using com.Shared.Core;
using System.Threading.Tasks;

namespace com.Service
{
    public class LandingPageService : ILandingPageService
    {
        private readonly IMailer mailer;

        public LandingPageService(IMailer mailer)
        {
            this.mailer = mailer;
        }

        public async Task SendApplyJobByEmail(ApplyJobForAdd applyJobForAdd)
        {
            var emailBody = Resources.SendApplyJobByEmailTemplate;
            emailBody = emailBody.Replace("##CareerTitle##", applyJobForAdd.CareerTitle);
            emailBody = emailBody.Replace("##CareerType##", applyJobForAdd.CareerType);
            emailBody = emailBody.Replace("##CareerLocation##", applyJobForAdd.CareerLocation);
            emailBody = emailBody.Replace("##FirstName##", applyJobForAdd.FirstName);
            emailBody = emailBody.Replace("##LastName##", applyJobForAdd.LastName);
            emailBody = emailBody.Replace("##Email##", applyJobForAdd.Email);
            emailBody = emailBody.Replace("##BirthDate##", applyJobForAdd.BirthDate);
            emailBody = emailBody.Replace("##City##", applyJobForAdd.City);
            emailBody = emailBody.Replace("##Country##", applyJobForAdd.Country);
            emailBody = emailBody.Replace("##PhoneNumber##", applyJobForAdd.PhoneNumber);
            emailBody = emailBody.Replace("##Education##", applyJobForAdd.Education);
            emailBody = emailBody.Replace("##Experience##", applyJobForAdd.Experience);
           
            await mailer.SendEmailAsync("info@mobilityintel.com", $"New job application from {applyJobForAdd.FirstName} {applyJobForAdd.LastName}", emailBody, applyJobForAdd.File);
        }
        public async Task ResponseOnSubmitting(ApplyJobForAdd applyJobForAdd)
        {
            var emailBody = Resources.ResponseOnSubmittingTemplate;
            emailBody = emailBody.Replace("##CareerTitle##", applyJobForAdd.CareerTitle);
       
            emailBody = emailBody.Replace("##FirstName##", applyJobForAdd.FirstName);
            emailBody = emailBody.Replace("##LastName##", applyJobForAdd.LastName);

            await mailer.SendEmailAsync(applyJobForAdd.Email, "New job application ", emailBody, applyJobForAdd.File);
        }
        public async Task SendMessageByEmail(ContactMessageForAdd contactMessageForAdd)
        {
            var emailBody = Resources.sendMessageByEmailTemplate;
            emailBody = emailBody.Replace("##FullName##", contactMessageForAdd.FullName);
            emailBody = emailBody.Replace("##Company##", contactMessageForAdd.Company);
            emailBody = emailBody.Replace("##Email##", contactMessageForAdd.Email);
            emailBody = emailBody.Replace("##PhoneNumber##", contactMessageForAdd.PhoneNumber);
            emailBody = emailBody.Replace("##Message##", contactMessageForAdd.Message);
            emailBody = emailBody.Replace("##Reason##", contactMessageForAdd.Reason);
            emailBody = emailBody.Replace("##Subject##", contactMessageForAdd.Subject);
            if (contactMessageForAdd.SendTo.Contains("@mobilityintel.com"))
                await mailer.SendEmailAsync(contactMessageForAdd.SendTo, $"New message received from {contactMessageForAdd.FullName}", emailBody);
            else
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.InvalidEmail);
        }
    }
}