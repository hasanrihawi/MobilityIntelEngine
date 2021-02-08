using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class LinkActivity : BaseEntity
    {
        public long LinkId { get; set; }
        public Link Link { get; set; }

        public LinkActivityStatus Status { get; set; }

        public long ResponseStatus { get; set; }

        /// <summary>
        /// Represent's lantency of processing link (by minutes)
        /// </summary>
        public int ExecutionLatency { get; set; }

        public string Description { get; set; }
    }


    public enum LinkActivityStatus
    {
        None = 0,
        Success = 1,
        Failed_PriceNotFound = 2,
        Failed_PageNotFound = 3,
        Failed_PriceNotMatchRule = 4,
        Failed_LinkBlocked = 5,
        Failed_UnexpectedError = 6,
        Failed_ServerUnavailable = 7,
        Failed_PriceOutOfRange = 8
    }
}
