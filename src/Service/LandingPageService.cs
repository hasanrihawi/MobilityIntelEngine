using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Service.Properties;
using com.Shared.Core;
using com.Shared.Core.AppSettings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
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
            var emailBody = Resources.sendMessageByEmailTemplate;
            emailBody = emailBody.Replace("##Email##", applyJobForAdd.Email);
            emailBody = emailBody.Replace("##PhoneNumber##", applyJobForAdd.PhoneNumber);
            await mailer.SendEmailAsync("hany.ccc@hotmail.com", $"New job apply from {applyJobForAdd.FirstName}", emailBody, applyJobForAdd.File);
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
            await mailer.SendEmailAsync("hany.ccc@hotmail.com", $"New message received from {contactMessageForAdd.FullName}", emailBody);
        }
    }
}
