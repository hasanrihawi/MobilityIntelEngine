using System;
using System.Text;

namespace SqlGeneratorApp
{
    class Program
    {
        static void Main(string[] args)
        {



            StringBuilder editionhourly = new StringBuilder();
            for (int editionId = 1; editionId < 5; editionId++)
            {
                DateTime startDate = new DateTime(2020, 8, 1, 8, 0, 0).ToUniversalTime();
                var difference = DateTime.UtcNow - startDate;
                var randomd = new Random();
                int price = 300 * randomd.Next(2, 5);
                for (int i = 0; i <= difference.Days; i++)
                {
                    var currentDay = startDate.AddDays(i);
                    for (int z = 0; z <= 9; z++)
                    {
                        string query = $"INSERT INTO `mobilityintedbcluster`.`EditionHourly` (`ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `EditionId`, `AveragePrice`, `TimeFrame`) " +
                                            $"VALUES (uuid(), '0', '2020-07-27 15:53:02.901853', '2020-07-27 15:53:02.901853', {editionId}, {price + randomd.Next(-50, 50)}, '{currentDay:yyyy-MM-dd HH:mm:ss}');";
                        editionhourly.AppendLine(query);
                        currentDay = currentDay.AddHours(1);
                    }
                }
            }
            string editionhourlyQuery = editionhourly.ToString();

            StringBuilder editionDaily = new StringBuilder();
            for (int editionId = 1; editionId < 5; editionId++)
            {
                DateTime startDate = new DateTime(2015, 1, 1, 0, 0, 0);
                var difference = DateTime.Now - startDate;
                var randomd = new Random();
                int price = 300 * randomd.Next(2, 5);
                for (int i = 0; i <= difference.Days; i++)
                {
                    var currentDay = startDate.AddDays(i);

                    double averagePrice = price + randomd.Next(-50, 50);
                    double open = price + randomd.Next(-50, 50);
                    double close = price + randomd.Next(-50, 50);
                    double highest = price + randomd.Next(50, 100);
                    double lowest = price + randomd.Next(-100, -50);
                    double ratio = Math.Round((((close - open) / open) * 100), 2);

                    string query = $"INSERT INTO `mobilityintedbcluster`.`EditionDaily` (`ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `EditionId`, `AveragePrice`, `Open`, `Close`, `Highest`, `Lowest`, `Ratio`, `TimeFrame`) " +
                        $"VALUES (uuid(), '0', '2020-07-27 15:53:02.901853', '2020-07-27 15:53:02.901853', {editionId}, {averagePrice}, {open}, {close}, {highest}, {lowest}, {ratio}, '{currentDay:yyyy-MM-dd HH:mm:ss}');";
                    editionDaily.AppendLine(query);
                }
            }
            string editionDailyQuery = editionDaily.ToString();


        }
    }
}
