using com.API.Models.SearchModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace com.API.Models
{
    public class EditionSearchForReturn
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public EditionSearchConfidence Confidence { get; set; }

        public string ProvidedName { get; set; }

        public List<EditionForReturn> MatchedEditions { get; set; }

        public List<EditionAttributeForSearch> ProvidedAttributes { get; set; }

        public EditionSearchForReturn()
        {
            MatchedEditions = new List<EditionForReturn>();
        }
    }

    public enum EditionSearchConfidence
    {
        [EnumMember(Value = "Excellent")]
        Excellent,
        [EnumMember(Value = "Good")]
        Good,
        [EnumMember(Value = "Bad")]
        Bad
    }

}
