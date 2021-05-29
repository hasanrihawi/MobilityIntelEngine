using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class PostReportForReturn
    {
        public PostForReturn Post { get; set; }

        public PostReportTypeEnum ReportType { get; set; }

        public DateTime CreatedDate { get; set; }

        public UserForReturn CreatedBy { get; set; }
    }
}
