using System.Text.RegularExpressions;

namespace com.Shared.Core
{
    public class ServiceVersionExtractor
    {
        public static string extractVersion(string pathBase)
        {
            Regex regex = new Regex(@".*\/(?<version>(v\d+)(\.\d+)*)(\/?.*)");
            Match match = regex.Match(pathBase);
            return match.Groups["version"].Value;
        }
    }
}
