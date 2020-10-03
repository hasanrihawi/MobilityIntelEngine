using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IDataCalculatorAgentService
    {
        bool CanRunNow();

        Task<DataCalculatorAgentResult> Process();
    }

    public class DataCalculatorAgentResult
    {
        public List<string> Errors { get; set; }

        public DataCalculatorAgentResult()
        {
            Errors = new List<string>();
        }
    }
}
