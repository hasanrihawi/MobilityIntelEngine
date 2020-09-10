using System;
using System.Collections.Generic;
using System.Text;

namespace com.Service.DataCollectorAgent
{
    public class DataCollectorAgentResult
    {
        public Dictionary<string, int> ProviderBlocked { get; set; }
        public Dictionary<string, int> ProviderSuccess { get; set; }


        public DataCollectorAgentResult()
        {
            ProviderBlocked = new Dictionary<string, int>();
            ProviderSuccess = new Dictionary<string, int>();
        }
    }
}
