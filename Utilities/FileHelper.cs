using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
using System.Text.RegularExpressions;

namespace DataAccessLayer.Utilities
{
    public static class FileHelper
    {
        public static readonly string  CategoryPath = "C:\\Users\\Asus\\source\\repos\\StoreHouse\\DataAccessLayer\\Data\\Category.json";
        public static readonly string ProductPath = "C:\\Users\\Asus\\source\\repos\\StoreHouse\\DataAccessLayer\\Data\\Product.json";
        public static readonly string OrderPath = "C:\\Users\\Asus\\source\\repos\\StoreHouse\\DataAccessLayer\\Data\\Order.json";
        public static readonly string UserPath = "C:\\Users\\Asus\\source\\repos\\StoreHouse\\DataAccessLayer\\Data\\User.json";
        public static void CreateFile(string path)
        {
            if (!File.Exists(path))
            {
                File.WriteAllText(path, "[]"); 
            }
        }
        public static bool IsJsonFile(string fileName)
        {
            return Regex.IsMatch(fileName, @"\.json$", RegexOptions.IgnoreCase);
        }
      
    }
}
