using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class Provider : BaseModel
    {
        public string Name { get; set; }

        public string StartText { get; set; }
        public string EndText { get; set; }
        public string PriceExpressions { get; set; }
        public bool IsMixedIterations { get; set; }
        public int IterationPeriodByMinutes { get; set; }
    }
}
