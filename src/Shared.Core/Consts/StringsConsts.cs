namespace com.Shared.Core
{
    public static class StringsConsts
    {
        public static class Services
        {
            public static string AdminApi = "AdminApi";
            public static string ExperienceApi = "ExperienceApi";
            public static string DataCalculatorAgentApi = "DataCalculatorAgentApi";
            public static string DataCollectorAgentApi = "DataCollectorAgentApi";

        }

        public static class HttpClientServices
        {
            public static string AuthenticationService = "authenticationService";
            public static string AuditService = "auditService";
            public static string NotificationService = "notificationService";
        }

        public static class Locations
        {
            public static string ContentType = "Content-Type";
            public static string RequestBody = "Request Body";
            public static string RequestBodyFormat = "Request Body";
            public static string InternalOperation = "Internal Operation";

            public static string Authorization = "authorization";
            public static string Authentication = "Authentication";
        }

        public static class Metrics
        {
            public static string Namespace = "DataAgentApi";

            public static string CalculatorNamespace = "CalculatorAgentApi";

            public static string MetricDatumPending = "PendingToProcess";
            public static string MetricAverageLatency = "AverageLatency";


            public static string CalculatorPerformance = "CalculatorPerformance";
        }

    }
}
