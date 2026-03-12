using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


namespace Core.Utilities
{
    public static class JsonUtil
    {
        public static List<T> ReadJsonSectionArray<T>(string relativePath, string sectionKey)
        {
            string fullPath = Path.Combine(AppContext.BaseDirectory, "Resources", relativePath);
            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"Could not find file: {fullPath}");

            string json = File.ReadAllText(fullPath);
            var jObject = JObject.Parse(json);
            var section = jObject[sectionKey];
            if (section == null)
                throw new Exception($"Section '{sectionKey}' not found in JSON file: {relativePath}");

            return section.ToObject<List<T>>() ?? new List<T>();
        }

        public static IEnumerable<T> GetJsonDtoData<T>(string fileName, string? sectionName = null)
        {
            string fullPath = Path.Combine(AppContext.BaseDirectory, "Resources", fileName);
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