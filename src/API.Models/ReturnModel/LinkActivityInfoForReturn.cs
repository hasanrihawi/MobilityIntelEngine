using System;
using System.Collections.Generic;

namespace com.API.Models
{
    public class LinkActivityInfoForReturn
    {
        public Guid LinkReferenceId { get; set; }
        public string ProviderName { get; set; }
        public string Url { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public LinkActivityStatusForReturn Status { get; set; }
        public long? ResponseStatus { get; set; }
        public DateTime? LastActivityDate { get; set; }
        public ActivityDayInfo ActivityDayInfo { get; set; }
    }

    public class ActivityDayInfo
    {
        public DateTime TimeFrame { get; set; }
        public List<ActivityDayStatusCount> ActivityDayByStatus { get; set; }
        public int Count { get; set; }
    }

    public class ActivityDayStatusCount
    {
        public string Status { get; set; }
        public int Count { get; set; }
    }

    public enum LinkActivityStatusForReturn
    {
        Non = 0,
        Success = 1,
        Failed_PriceNotFound = 2,
        Failed_PageNotFound = 3,
        Failed_PriceNotMatchRule = 4,
        Failed_LinkBlocked = 5,
        Failed_UnexpectedError = 6,
    }
}
