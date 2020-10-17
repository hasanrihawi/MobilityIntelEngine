
using System;
using System.Collections.Generic;
using System.Text;

namespace SeedGeneratorProd
{
    public class Attribute
    {
        public string Sort { get; set; }
        public string Name { get; set; }
        public List<string> MandatoryAttributes { get; set; }
        public List<string> OptionalAttributes { get; set; }

    }
}
