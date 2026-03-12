using Service.Const;
using Service.DTOs.DTOs;

using static Core.Utils.JsonFileUtils;

namespace Test.DataProvider
{
    public class AccountDataProvider
    {
        private static Dictionary<string, AccountDto> _accountData;

        public static Dictionary<string, AccountDto> LoadDeleteBookDataFile()
        {
            if (_accountData == null || _accountData.Count == 0)
            {
                _accountData = JsonFileUltils.ReadJsonAndParse<Dictionary<string, AccountDto>>(
                    FilePathConst.ACCOUNT_DATA);
            }
            return _accountData;
        }

        public static AccountDto CorrectAccount()
        {
            return LoadDeleteBookDataFile()["correct_account"];
        }
        public static AccountDto WrondAccount()
        {
            return LoadDeleteBookDataFile()["wrong_account"];
        }
    }
}