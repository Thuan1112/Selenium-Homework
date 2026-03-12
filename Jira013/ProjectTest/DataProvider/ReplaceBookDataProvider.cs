using Service.Const;
using Service.DTOs.DTOs;

using static Core.Utils.JsonFileUtils;

namespace Test.DataProvider
{
    public class ReplaceBookDataProvider
    {
        private static Dictionary<string, ReplaceBookDataDto> _replaceData;

        public static Dictionary<string, ReplaceBookDataDto> LoadReplaceBookDataFile()
        {
            if (_replaceData == null || _replaceData.Count == 0)
            {
                _replaceData = JsonFileUltils.ReadJsonAndParse<Dictionary<string, ReplaceBookDataDto>>(
                    FilePathConst.REPLACE_BOOK_DATA);
            }
            return _replaceData;
        }
        public static IEnumerable<ReplaceBookDataDto> ReplaceValidBook()
        {
            yield return LoadReplaceBookDataFile()[TestDataKeyConst.REPLACE_BOOK_SUCCESS];
        }
        public static IEnumerable<ReplaceBookDataDto> ReplaceOldBookNotFound()
        {
            yield return LoadReplaceBookDataFile()[TestDataKeyConst.REPLACE_BOOK_NOTFOUND_OLD_BOOK];
        }
        public static IEnumerable<ReplaceBookDataDto> ReplaceNewBookNotFound()
        {
            yield return LoadReplaceBookDataFile()[TestDataKeyConst.REPLACE_BOOK_NOTFOUND_NEW_BOOK];
        }
        public static IEnumerable<ReplaceBookDataDto> ReplaceBookNotFoundUser()
        {
            yield return LoadReplaceBookDataFile()[TestDataKeyConst.REPLACE_BOOK_NOTFOUND_USER];
        }
        public static IEnumerable<ReplaceBookDataDto> ReplaceBookWrongUser()
        {
            yield return LoadReplaceBookDataFile()[TestDataKeyConst.REPLACE_BOOK_WRONG_USER];
        }
        public static IEnumerable<ReplaceBookDataDto> UserNotFound()
        {
            yield return LoadReplaceBookDataFile()[TestDataKeyConst.REPLACE_BOOK_NOTFOUND_USER];
        }
        public static IEnumerable<ReplaceBookDataDto> NoAuthen()
        {
            yield return LoadReplaceBookDataFile()[TestDataKeyConst.REPLACE_BOOK_NO_AUTHEN];
        }
    }
}