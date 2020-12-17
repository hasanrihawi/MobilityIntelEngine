using System;
using System.Collections.Generic;

namespace com.API.Models
{
    public class LinkStatisticsForReturn
    {
        public Guid LinkReferenceId { get; set; }
        public string ProviderName { get; set; }
        public string ProductName { get; set; }
        public string BrandName { get; set; }
        public string CategoryName { get; set; }
        public string Url { get; set; }
        public Guid SpecificationReferenceId { get; set; }
        public string SpecificationName { get; set; }
        public bool IsActive { get; set; }
        public bool IsReported { get; set; }
        public string CreatedBy { get; set; }
        public DateTime ReportDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Status { get; set; }
        public long? ResponseStatus { get; set; }
        public DateTime? LastActivityDate { get; set; }
        public string LastActivityDescription { get; set; }
        public ActivityDayInfoForReturn ActivityDayInfo { get; set; }
    }

    public class ActivityDayInfoForReturn
    {
        public DateTime TimeFrame { get; set; }
        public List<ActivityDayStatusCountForReturn> ActivityDayByStatus { get; set; }
        public int Count { get; set; }
    }

    public class ActivityDayStatusCountForReturn
    {
        public string Status { get; set; }
        public int Count { get; set; }
    }
}
