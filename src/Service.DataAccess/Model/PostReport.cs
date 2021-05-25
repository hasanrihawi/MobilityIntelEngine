using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class PostReport : BaseEntity, IBaseAudit
    {
        public long PostId { get; set; }

        public Post Post { get; set; }

        public PostReportTypeEnum ReportType { get; set; }

        public long CreatedById { get; set; }
        public User CreatedBy { get; set; }
    }

    public enum PostReportTypeEnum
    {
        Suspicious,
        Spam,
        Scam,
        Harmful,
        Others,
    }
}
