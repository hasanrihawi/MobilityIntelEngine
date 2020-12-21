using Amazon.CloudWatch;
using Amazon.CloudWatch.Model;
using com.Shared.Core;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Helper
{
    public static class MetricsHelper
    {
        public static async Task PushMetricsAsync(this IAmazonCloudWatch _amazonCloudWatch, int pending, double avgLatency)
        {
            try
            {
                var envName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                await _amazonCloudWatch.PutMetricDataAsync(new PutMetricDataRequest
                {
                    Namespace = $"{envName}-{StringsConsts.Metrics.Namespace}",
                    MetricData = new List<MetricDatum>
                    {
                        new MetricDatum
                        {
                            MetricName = StringsConsts.Metrics.MetricDatumPending,
                            Value = pending,
                            Unit = StandardUnit.Count,
                            TimestampUtc = DateTime.UtcNow,
                        },

                        new MetricDatum
                        {
                            MetricName = StringsConsts.Metrics.MetricAverageLatency,
                            Value = avgLatency,
                            Unit = StandardUnit.Seconds,
                            TimestampUtc = DateTime.UtcNow,
                        },

                    }
                });
            }
            catch (Exception ex)
            {
                typeof(MetricsHelper).Log().LogError(ex, "Failed to send CloudWatch Metric (Pending)");
            }
        }


        public static async Task PushCalculatorMetricsAsync(this IAmazonCloudWatch _amazonCloudWatch, double performance)
        {
            try
            {
                var envName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                await _amazonCloudWatch.PutMetricDataAsync(new PutMetricDataRequest
                {
                    Namespace = $"{envName}-{StringsConsts.Metrics.Namespace}",
                    MetricData = new List<MetricDatum>
                    {
                        new MetricDatum
                        {
                            MetricName = StringsConsts.Metrics.CalculatorPerformance,
                            Value = performance,
                            Unit = StandardUnit.Seconds,
                            TimestampUtc = DateTime.UtcNow,
                        },
                    }
                });
            }
            catch (Exception ex)
            {
                typeof(MetricsHelper).Log().LogError(ex, "Failed to send CloudWatch Metric (CalculatorPerformance)");
            }
        }
    }
}
