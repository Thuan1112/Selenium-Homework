namespace Core.Shared
{
    public class DataStorage
    {
        private static AsyncLocal<Dictionary<string, object>> _dataStorage = new AsyncLocal<Dictionary<string, object>>();
        public static void InitStorage()
        {
            _dataStorage.Value = new Dictionary<string, object>();
        }

        public static void SetData(string key, object value)
        {
            if (_dataStorage.Value == null)
            {
                InitStorage();
            }
            _dataStorage.Value![key] = value;
        }

        public static object? GetData(string key)
        {
            if (_dataStorage.Value == null || !_dataStorage.Value.ContainsKey(key))
            {
                return null;
            }
            return _dataStorage.Value.GetValueOrDefault(key);
        }

        public static void ClearData()
        {
            if (_dataStorage.Value is not null)
            {
                _dataStorage.Value.Clear();
            }
        }
    }
}