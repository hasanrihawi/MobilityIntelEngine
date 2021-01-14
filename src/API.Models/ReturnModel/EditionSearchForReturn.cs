using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class EditionSearchForReturn
    {
        public string ProvidedName { get; set; }

        public List<EditionForReturn> MatchedEditions { get; set; }

        public EditionSearchConfidence Confidence { get; set; }

        public EditionSearchForReturn()
        {
            MatchedEditions = new List<EditionForReturn>();
        }
    }

    public enum EditionSearchConfidence
    {
        Excellent,
        Good,
        Bad
    }

}
