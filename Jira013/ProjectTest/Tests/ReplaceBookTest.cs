using Core.DTOs.Resquests;

using Service.Const;
using Service.DTOs.DTOs;
using Service.Extensions;
using Service.Services;

using Test.Core.Extensions;
using Test.DataProvider;

namespace Test.Tests
{
    public class ReplaceBookTest : BaseTest
    {
        [Test]
        [Category("replace"), Category("success")]
        [TestCaseSource(typeof(ReplaceBookDataProvider), nameof(ReplaceBookDataProvider.ReplaceValidBook))]
        public async Task ReplaceBookSuccess(ReplaceBookDataDto dto)
        {
            BookService.DeleteAllBooksWithUnameAndPass(dto.OwnerId, dto.RequestingUsername, dto.RequestingPassword);
            AddBookRequest addBookdata = new AddBookRequest(dto.OwnerId, dto.Isbn);

            await BookService.AddBookWithUnameAndPasswordAsync(addBookdata, dto.RequestingUsername, dto.RequestingPassword);

            BookService.StoreUserToDeleteBookLater(dto.OwnerId, dto.RequestingUsername, dto.RequestingPassword);

            var deleteBookResponse = await BookService.ReplaceBookUsingUnameAndPassAsync(dto.OwnerId, dto.Isbn, dto.NewIsbn, dto.RequestingUsername, dto.RequestingPassword);
            deleteBookResponse.VerifyStatusCodeOk();

            await deleteBookResponse.VerifySchema(FilePathConst.REPLACE_BOOK_SUCCESS_SCHEMA);
        }

        [Test]
        [Category("replace"), Category("fail")]
        [TestCaseSource(typeof(ReplaceBookDataProvider), nameof(ReplaceBookDataProvider.ReplaceValidBook))]
        public async Task ReplaceBookNotOwn(ReplaceBookDataDto dto)
        {
            await BookService.ReplaceBookUsingUnameAndPassAsync(dto.OwnerId, dto.Isbn, dto.NewIsbn, dto.RequestingUsername, dto.RequestingPassword);

            var deleteBookResponse = await BookService.ReplaceBookUsingUnameAndPassAsync(dto.OwnerId, dto.Isbn, dto.NewIsbn, dto.RequestingUsername, dto.RequestingPassword);
            deleteBookResponse.VerifyStatusCodeBadRequest();
            deleteBookResponse.VerifyErrorPayload(ErrorConst.DELETE_NOT_OWN_BOOK_CODE, ErrorConst.DELETE_NOT_OWN_BOOK_MSG);
        }

        [Test]
        [Category("replace"), Category("fail")]
        [TestCaseSource(typeof(ReplaceBookDataProvider), nameof(ReplaceBookDataProvider.ReplaceOldBookNotFound))]
        public async Task ReplaceOldBookNotFound(ReplaceBookDataDto dto)
        {
            var deleteBookResponse = await BookService.ReplaceBookUsingUnameAndPassAsync(dto.OwnerId, dto.Isbn, dto.NewIsbn, dto.RequestingUsername, dto.RequestingPassword);
            deleteBookResponse.VerifyStatusCodeBadRequest();
            deleteBookResponse.VerifyErrorPayload(ErrorConst.DELETE_NOT_OWN_BOOK_CODE, ErrorConst.DELETE_NOT_OWN_BOOK_MSG);
        }

        [Test]
        [Category("replace"), Category("fail")]
        [TestCaseSource(typeof(ReplaceBookDataProvider), nameof(ReplaceBookDataProvider.ReplaceOldBookNotFound))]
        public async Task ReplaceNewBookNotFound(ReplaceBookDataDto dto)
        {
            var deleteBookResponse = await BookService.ReplaceBookUsingUnameAndPassAsync(dto.OwnerId, dto.Isbn, dto.NewIsbn, dto.RequestingUsername, dto.RequestingPassword);
            deleteBookResponse.VerifyStatusCodeBadRequest();
            deleteBookResponse.VerifyErrorPayload(ErrorConst.DELETE_NOT_OWN_BOOK_CODE, ErrorConst.DELETE_NOT_OWN_BOOK_MSG);
        }

        [Test]
        [Category("replace"), Category("fail")]
        [TestCaseSource(typeof(ReplaceBookDataProvider), nameof(ReplaceBookDataProvider.ReplaceBookNotFoundUser))]
        public async Task ReplaceBookUserNotFound(ReplaceBookDataDto dto)
        {
            await BookService.ReplaceBookUsingUnameAndPassAsync(dto.OwnerId, dto.Isbn, dto.NewIsbn, dto.RequestingUsername, dto.RequestingPassword);

            var deleteBookResponse = await BookService.ReplaceBookUsingUnameAndPassAsync(dto.OwnerId, dto.Isbn, dto.NewIsbn, dto.RequestingUsername, dto.RequestingPassword);
            deleteBookResponse.VerifyStatusCodeBadRequest();
            deleteBookResponse.VerifyErrorPayload(ErrorConst.DELETE_NOT_OWN_BOOK_CODE, ErrorConst.DELETE_NOT_OWN_BOOK_MSG);
        }

        [Test]
        [Category("replace"), Category("fail")]
        [TestCaseSource(typeof(ReplaceBookDataProvider), nameof(ReplaceBookDataProvider.ReplaceBookWrongUser))]
        public async Task ReplaceBookWrongUserId(ReplaceBookDataDto dto)
        {
            //Make sure user does not own book
            await BookService.ReplaceBookUsingUnameAndPassAsync(dto.OwnerId, dto.Isbn, dto.NewIsbn, dto.RequestingUsername, dto.RequestingPassword);

            var deleteBookResponse = await BookService.ReplaceBookUsingUnameAndPassAsync(dto.OwnerId, dto.Isbn, dto.NewIsbn, dto.RequestingUsername, dto.RequestingPassword);
            deleteBookResponse.VerifyStatusCodeUnauthorized();
            deleteBookResponse.VerifyErrorPayload(ErrorConst.NOT_AUTHORIZED_CODE, ErrorConst.NOT_AUTHORIZED_MSG);
        }

        [Test]
        [Category("replace"), Category("fail")]
        [TestCaseSource(typeof(ReplaceBookDataProvider), nameof(ReplaceBookDataProvider.ReplaceBookWrongUser))]
        public async Task ReplaceBookNoAuthen(ReplaceBookDataDto dto)
        {
            //Make sure user does not own book
            await BookService.ReplaceBookUsingUnameAndPassAsync(dto.OwnerId, dto.Isbn, dto.NewIsbn, dto.RequestingUsername, dto.RequestingPassword);

            var deleteBookResponse = await BookService.ReplaceBookUsingUnameAndPassAsync(dto.OwnerId, dto.Isbn, dto.NewIsbn, dto.RequestingUsername, dto.RequestingPassword);
            deleteBookResponse.VerifyStatusCodeUnauthorized();
            deleteBookResponse.VerifyErrorPayload(ErrorConst.NOT_AUTHORIZED_CODE, ErrorConst.NOT_AUTHORIZED_MSG);
        }
    }
}