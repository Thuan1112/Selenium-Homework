using Core.DTOs.DTOs;

using Service.Const;

using static Core.Utils.JsonFileUtils;

namespace Test.DataProvider;

public class DeleteBookDataProvider
{
    private static Dictionary<string, DeleteBookDto> _deleteData;

    public static Dictionary<string, DeleteBookDto> LoadDeleteBookDataFile()
    {
        if (_deleteData == null || _deleteData.Count == 0)
        {
            _deleteData = JsonFileUltils.ReadJsonAndParse<Dictionary<string, DeleteBookDto>>(
                FilePathConst.DELETE_BOOK_DATA);
        }
        return _deleteData;
    }
    public static IEnumerable<DeleteBookDto> DeleteValidBook()
    {
        yield return LoadDeleteBookDataFile()[TestDataKeyConst.DEL_BOOK_SUCCESS];
    }
    public static IEnumerable<DeleteBookDto> DeleteBookNotFound()
    {
        yield return LoadDeleteBookDataFile()[TestDataKeyConst.DEL_BOOK_NOTFOUND_BOOK];
    }
    public static IEnumerable<DeleteBookDto> DeleteBookNotFoundUser()
    {
        yield return LoadDeleteBookDataFile()[TestDataKeyConst.DEL_BOOK_NOTFOUND_USER];
    }
    public static IEnumerable<DeleteBookDto> DeleteBookWrongUser()
    {
        yield return LoadDeleteBookDataFile()[TestDataKeyConst.DEL_BOOK_WRONG_USER];
    }
    public static IEnumerable<DeleteBookDto> UserNotFound()
    {
        yield return LoadDeleteBookDataFile()[TestDataKeyConst.DEL_BOOK_NOTFOUND_USER];
    }
    public static IEnumerable<DeleteBookDto> NoAuthen()
    {
        yield return LoadDeleteBookDataFile()[TestDataKeyConst.DEL_BOOK_NO_AUTHEN];
    }
}