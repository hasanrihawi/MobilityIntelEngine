using com.Shared.Core.Consts;
using System;
using System.Linq;

namespace com.Shared.Core
{
    public class CurrentRequestData : ICurrentRequestData
    {
        public CurrentRequestData()
        {
            ServiceId = "";
            CorrelationId = Guid.NewGuid();
            RequestStartDate = DateTime.UtcNow;
        }
        public string ServiceId { get; private set; }
        public Guid CorrelationId { get; private set; }
        public string Authorization { get; set; }
        public DateTime RequestStartDate { get; set; }
        public long? UserId { get; set; }
        public Guid? UserReferenceId { get; set; }
        public string UserExternalReferenceId { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }

        public void Set(string authorization, string correlationId = null)
        {
            Authorization = authorization?.Split(",").First();
            if (!string.IsNullOrEmpty(correlationId?.Trim()))
                CorrelationId = Guid.Parse(correlationId.Split(",").First());

            extractClaimsFromToken();
            calculateOrganizationId();
        }

        private void extractClaimsFromToken()
        {
            var tokenInfo = new TokenExtractor(Authorization);
            if (!tokenInfo.TokenExtracted)
                return;
            if (int.TryParse(tokenInfo.Claims.FirstOrDefault(x => x.Type == "https://mobilityintel.com/id").Value, out var _userId))
                UserId = _userId;

            if (Guid.TryParse(tokenInfo.Claims.FirstOrDefault(x => x.Type == "https://mobilityintel.com/referenceId").Value, out var _userReferenceId))
                UserReferenceId = _userReferenceId;

            UserExternalReferenceId = tokenInfo.Claims.FirstOrDefault(x => x.Type == "https://mobilityintel.com/externalReferenceId").Value;

            FullName = tokenInfo.Claims.FirstOrDefault(x => x.Type == "https://mobilityintel.com/fullName").Value;
            UserName = tokenInfo.Claims.FirstOrDefault(x => x.Type == "https://mobilityintel.com/userName").Value;
            Email = tokenInfo.Claims.FirstOrDefault(x => x.Type == "https://mobilityintel.com/email").Value;

        }

        private void calculateOrganizationId()
        {
            var tokenInfo = new TokenExtractor(Authorization);
            if (!tokenInfo.TokenExtracted)
                return;
        }
        public void SetServiceVersion(string serviceVersion = "")
        {
            ServiceId = ConfigurationConsts.ServiceId.Replace("{version}", serviceVersion);
        }


    }
}
