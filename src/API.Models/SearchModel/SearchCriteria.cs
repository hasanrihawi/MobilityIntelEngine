using System;
using System.Collections.Generic;

namespace com.API.Models
{
    public class SearchCriteria
    {
        public SearchCriteria()
        {
            Take = 20;
            Skip = 0;
            AttributeCriteria = new List<AttributeCriteria>();
        }

        public int Take { set; get; }
        public int Skip { get; set; }

        public string[] BrandNames { get; set; }
        public Guid? ReferenceId { get; set; }
        public Guid? UserReferenceId { get; set; }
        public string[] CategoryNames { get; set; }
        public List<AttributeCriteria> AttributeCriteria { get; set; }
        public string ProductName { get; set; }
        public Guid? ProductReferenceId { get; set; }
        public Guid? SpecificationReferenceId { get; set; }
        public Guid? AttributeNameReferenceId { get; set; }
        public string EditionName { get; set; }
        public string PostDescription { get; set; }
        public string TagName { get; set; }
        public bool IsEditionAttribute { get; set; } = true;
        public string UserName { get; set; }
        public string Email { get; set; }
        public string BusinessName { get; set; }
        public string ExternalReferenceId { get; set; }
        public int? MinPrice { get; set; }
        public int? MaxPrice { get; set; }
        public OrderByCriteria OrderByCriteria { get; set; }

        public string[] TopicName { get; set; }

        /// <summary>
        /// This filter will affect the query results to be only related to the selected day only.
        /// </summary>
        public TimeFrameEnum TimeFrameEnum { get; set; }
        public DateTime? TimeFrameSpecificEndTime { get; set; }
        public LinkActivityStatusEnum? LinkActivityStatusEnum { get; set; }
        public Guid? LinkReferenceId { get; set; }
        public string ProviderName { get; set; }
    }

    public class AttributeCriteria
    {
        public string AttributeKey { get; set; }
        public List<string> AttributeValues { get; set; }
    }

    public enum TimeFrameEnum
    {
        TwoHours,
        SixHours,
        Day,
        TwoDays,
        FiveDays,
    }

    //public enum LinkActivityStatusEnum
    //{
    //    None = 0,
    //    Success = 1,
    //    Failed_PriceNotFound = 2,
    //    Failed_PageNotFound = 3,
    //    Failed_PriceNotMatchRule = 4,
    //    Failed_LinkBlocked = 5,
    //    Failed_UnexpectedError = 6,
    //    Failed_ServerUnavailable = 7,
    //    Failed_PriceOutOfRange = 8
    //}
}
