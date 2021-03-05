using System;

namespace com.API.Models
{
    public class LinkForReturn
    {
        public Guid ReferenceId { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid SpecificationReferenceId { get; set; }
        public string ProductName { get; set; }
        public string BrandName { get; set; }
        public string CategoryName { get; set; }
        public string SpecificationName { get; set; }
        public Guid ProviderReferenceId { get; set; }
        public string ProviderName { get; set; }
        public string Url { get; set; }
        public bool IsActive { get; set; }
        public bool IsReported { get; set; }
        public string CreatedBy { get; set; }
        public DateTime ReportDate { get; set; }

        public DateTime? LastCall { get; set; }
        public LinkActivityStatusEnum LastStatus { get; set; }
        public string LastActivityDescription { get; set; }

        public bool ForceRead { get; set; }
    }

    public enum LinkActivityStatusEnum
    {
        None = 0,
        Success = 1,
        Failed_PriceNotFound = 2,
        Failed_PageNotFound = 3,
        Failed_PriceNotMatchRule = 4,
        Failed_LinkBlocked = 5,
        Failed_UnexpectedError = 6,
        Failed_ServerUnavailable = 7,
        Failed_PriceOutOfRange = 8,
    }

}