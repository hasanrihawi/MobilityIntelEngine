using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class ProcessingTemplate : BaseEntity
    {
        public long ProviderId { get; set; }
        public Provider Provider { get; set; }
        public int Sort { get; set; }
        public string StartText { get; set; }
        public string EndText { get; set; }
        public string PriceExpressions { get; set; }
    }
}
