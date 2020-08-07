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
        public int UserId { get; set; }

        public void Set(string authorization, string correlationId)
        {
            Authorization = authorization.Split(",").First();
            if (!string.IsNullOrEmpty(correlationId?.Trim()))
                CorrelationId = Guid.Parse(correlationId.Split(",").First());

            calculateOrganizationId();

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
