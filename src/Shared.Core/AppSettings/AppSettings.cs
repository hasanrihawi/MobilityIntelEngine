using System;
using System.Collections.Generic;
using System.Text;

namespace com.Shared.Core.AppSettings
{
    public class AppSettings
    {
        public AppSettings()
        {
        }

        public LogSettings LogSettings { get; set; }
      
        public AuthenticationSettings AuthenticationSettings { get; set; }
        public ApplicationSettings ApplicationSettings { get; set; }

        public ConnectionStrings ConnectionStrings { get; set; }

        public DataCollectorAgentSettings DataCollectorAgentSettings { get; set; }

        public DataCalculatorAgentSettings DataCalculatorAgentSettings { get; set; }

        public SmtpSettings SmtpSettings { get; set; }

        public TwilioSettings TwilioSettings { get; set; }

        public ResourceSettings ResourceSettings { get; set; }
        public AuditSettings AuditSettings { get; set; }
        public NotificationSettings NotificationSettings { get; set; }
    }
}
