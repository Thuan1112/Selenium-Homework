using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Jira011_Practice.Utils
{
    public static class JsonUtil
    {
        public static IEnumerable<T> GetJsonDtoData<T>(string fileName, string? sectionName = null)
        {
            string fullPath = Path.Combine(AppContext.BaseDirectory, "TestData", fileName);
            if (!File.Exists(fullPath))
                throw new FileNotFoundException($" File not found: {fullPath}");

            var json = File.ReadAllText(fullPath);
            var jsonObject = JsonConvert.DeserializeObject<JObject>(json);

            var targetSection = sectionName ?? jsonObject.Properties().First().Name;
            var dataArray = jsonObject[targetSection]?.ToObject<List<T>>();

            return dataArray ?? new List<T>();
        }

    }
}