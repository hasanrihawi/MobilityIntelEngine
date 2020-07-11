namespace com.Shared.Core.AppSettings
{
    public class LogSettings
    {
        public LogSettings()
        {
            MinLogLevel = "Error";
        }
        public string MinLogLevel { get; set; }
    }
}