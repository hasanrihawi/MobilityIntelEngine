using com.Shared.Core.AppSettings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace com.API.Utilities
{
    public static class Statistics
    {
        public static Dictionary<string, int> OverviewBlocks = new Dictionary<string, int>();
        public static Dictionary<string, int> OverviewSuccess = new Dictionary<string, int>();

        public static Dictionary<string, int> LastOverviewBlocks = new Dictionary<string, int>();
        public static Dictionary<string, int> LastOverviewSuccess = new Dictionary<string, int>();

        public static int HitDataAgentCounts = 0;
        public static DateTime StartedAt;
        public static DateTime LastRunAt;

        public static void StartedNow()
        {
            StartedAt = DateTime.UtcNow;
        }

        public static void SetNewBlocks(Dictionary<string, int> newDic)
        {
            foreach (var item in newDic)
            {
                if (OverviewBlocks.ContainsKey(item.Key))
                {
                    OverviewBlocks[item.Key] += item.Value;
                }
                else
                {
                    OverviewBlocks.Add(item.Key, item.Value);
                }
            }

            LastOverviewBlocks = newDic;
        }


        public static void SetSuccess(Dictionary<string, int> newDic)
        {
            foreach (var item in newDic)
            {
                if (OverviewSuccess.ContainsKey(item.Key))
                {
                    OverviewSuccess[item.Key] += item.Value;
                }
                else
                {
                    OverviewSuccess.Add(item.Key, item.Value);
                }
            }

            LastOverviewSuccess = newDic;
        }

        public static void IncrementHitDataAgent()
        {
            HitDataAgentCounts += 1;
            LastRunAt = DateTime.UtcNow;
        }


        public static bool IsHealthy(AppSettings appSettings)
        {
            foreach (var item in OverviewBlocks)
            {
                if (item.Value >= appSettings.DataCollectorAgentSettings.MaxErrorsByProvider)
                {
                    return false;
                }
            }

            return true;
        }

    }
}
