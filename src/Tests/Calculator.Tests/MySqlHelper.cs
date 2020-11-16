using System;
using System.Collections.Generic;
using System.Text;

namespace Calculator.Tests
{
    public class MySqlHelper
    {
        public static string Normalize(string sql)
        {
            sql = sql.Replace("DELIMITER $$", "")
                     .Replace("DELIMITER ;", "")
                     .Replace("DELIMITER;", "")
                     .Replace("END $$", "END ;")
                     .Replace("$$", ";");
            
            return sql;
        }
    }
}
