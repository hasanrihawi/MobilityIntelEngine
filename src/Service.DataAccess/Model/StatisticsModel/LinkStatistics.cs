using System;
using System.Collections.Generic;

namespace Service.DataAccess.Model
{
    public class LinkStatistics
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
        public DateTime CreatedDate { get; set; }
        public DateTime ReportDate { get; set; }
        public int Total { get; set; }
        public int Success { get; set; }
        public int Failed { get; set; }
        public int Failed_PriceNotFound { get; set; }
        public int Failed_PageNotFound { get; set; }
        public int Failed_PriceNotMatchRule { get; set; }
        public int Failed_LinkBlocked { get; set; }
        public int Failed_UnexpectedError { get; set; }
        public int Failed_ServerUnavailable { get; set; }
        public DateTime LastActivityDate { get; set; }
        public LinkActivityStatus LastActivityStatus { get; set; }
        public string LastActivityDescription { get; set; }

    }

}
