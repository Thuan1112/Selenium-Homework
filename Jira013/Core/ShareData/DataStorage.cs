namespace Core.ShareData
{
    public class DataStorage
    {
        // public static string CREATED_BOOKS_USERS_KEY = "createdBooksUser";
        public static string CREATED_BOOKS_USER_ID_KEY = "createdBooksUserId";
        public static string CREATED_BOOKS_USER_USERNAME_KEY = "createdBooksUserUsername";
        public static string CREATED_BOOKS_USERS_PASSWORD_KEY = "createdBooksUserPassword";
        private static AsyncLocal<Dictionary<string, object>> _data = new AsyncLocal<Dictionary<string, object>>();
        public static void InitData()
        {
            _data.Value = new Dictionary<string, object>();
        }

        public static void SetData(string key, object value)
        {

            if (_data.Value is null)
            {
                InitData();
            }

            if (_data.Value.ContainsKey(key))
            {
                _data.Value[key] = value;
            }
            else
            {
                _data.Value.Add(key, value);
            }

        }

        public static object GetData(string key)
        {
            if (!_data.Value.ContainsKey(key))
            {
                return null;
            }
            return _data.Value.GetValueOrDefault(key);
        }

        public static Dictionary<string, object> GetAllData() => _data.Value;
        public static void ClearData()
        {
            if (_data.Value is not null)
            {
                _data.Value.Clear();
            }
        }

    }
}