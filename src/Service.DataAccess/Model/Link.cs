using System;
using System.ComponentModel.DataAnnotations;

namespace Service.DataAccess.Model
{
    public class Link : BaseEntity, IBaseAudit, IConcurrency
    {
        public Specification Specification { get; set; }
        public long SpecificationId { get; set; }

        public Provider Provider { get; set; }
        public long ProviderId { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsReported { get; set; }

        public DateTime ReportDate { get; set; }

        public string URL { get; set; }

        public long CreatedById { get; set; }

        public User CreatedBy { get; set; }

        public DateTime OriginalNextTime { get; set; }

        public DateTime NextTime { get; set; } = DateTime.UtcNow;

        public Guid BookSessionId { get; set; }

        [Timestamp]
        public DateTime Timestamp { get; set; }
    }
}
