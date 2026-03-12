using Core.DTOs.DTOs;

using Service.Const;

using static Core.Utils.JsonFileUtils;

namespace Test.DataProvider;

public class AddBookDataProvider
{
    private static Dictionary<string, AddBookDto> _addData;

    public static Dictionary<string, AddBookDto> LoadDeleteBookDataFile()
    {
        if (_addData == null || _addData.Count == 0)
        {
            _addData = JsonFileUltils.ReadJsonAndParse<Dictionary<string, AddBookDto>>(
                FilePathConst.ADD_BOOK_DATA);
        }
        return _addData;
    }
    public static IEnumerable<AddBookDto> AddValidBook()
    {
        yield return LoadDeleteBookDataFile()[TestDataKeyConst.ADD_BOOK_SUCCESS];
    }
    public static IEnumerable<AddBookDto> AddBookNotFound()
    {
        yield return LoadDeleteBookDataFile()[TestDataKeyConst.ADD_BOOK_NOTFOUND_BOOK];
    }
    public static IEnumerable<AddBookDto> AddBookWrongUser()
    {
        yield return LoadDeleteBookDataFile()[TestDataKeyConst.ADD_BOOK_WRONG_USER];
    }
    public static IEnumerable<AddBookDto> UserNotFound()
    {
        yield return LoadDeleteBookDataFile()[TestDataKeyConst.ADD_BOOK_NOTFOUND_USER];
    }
    public static IEnumerable<AddBookDto> NoAuthen()
    {
        yield return LoadDeleteBookDataFile()[TestDataKeyConst.ADD_BOOK_NO_AUTHEN];
    }
}
