using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.ReturnModel
{
    public class ImportForReturn
    {
        public int RowCount { get; set; }

        public int SpecificationAdded { get; set; }

        public int SpecificationAlreadyAdded { get; set; }

        public List<string> Errors { get; set; } = new List<string>();
    }
}
