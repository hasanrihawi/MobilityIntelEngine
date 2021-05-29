using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class PostReportForAdd
    {
        public Guid PostReferenceId { get; set; }
        public PostReportTypeEnum ReportType { get; set; }
    }

    public enum PostReportTypeEnum
    {
        Suspicious,
        Spam,
        Scam,
        Harmful,
        Others
    }
}
