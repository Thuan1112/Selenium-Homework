using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.IO;

namespace Jira010_Practice.Utils
{
    public static class JsonUtil
    {
        public static IEnumerable<IDictionary<string, string>> GetJsonData(string fileName)
        {
            string fullPath = Path.Combine(AppContext.BaseDirectory, "TestData", fileName);
            if (!File.Exists(fullPath))
                throw new FileNotFoundException($" File not found: {fullPath}");

            var json = File.ReadAllText(fullPath);
    
            // Đầu tiên đọc thành một JObject để lấy được mảng bên trong
            var jsonObject = JsonConvert.DeserializeObject<JObject>(json);
    
            // Lấy ra mảng dữ liệu từ property đầu tiên (giả sử là "loginInvalidData" hoặc property tương tự)
            var propertyName = jsonObject.Properties().First().Name;
            var dataArray = jsonObject[propertyName].ToObject<List<Dictionary<string, string>>>();
    
            return dataArray ?? new List<Dictionary<string, string>>();
        }
    }
}