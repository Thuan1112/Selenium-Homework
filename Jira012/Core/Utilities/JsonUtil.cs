using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Core.Utilities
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

        public static Dictionary<string, T> ReadJsonFile<T>(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The file {filePath} was not found.");
            }
            var json = File.ReadAllText(filePath);
            var data = JsonConvert.DeserializeObject<Dictionary<string, T>>(json);
            return data ?? new Dictionary<string, T>();
        }

        public static string ReadJsonFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The file {filePath} was not found.");
            }
            return File.ReadAllText(filePath);
        }

    }
}