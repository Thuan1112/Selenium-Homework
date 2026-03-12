using System.Net;

using Core.DTOs.DTOs;
using Core.DTOs.Resquests;

using FluentAssertions;

using Service.Const;
using Service.Extensions;
using Service.Services;

using Test.Core.Extensions;
using Test.DataProvider;

namespace Test.Tests
{
    public class DeleteBookTest : BaseTest
    {
        [Test]
        [Category("delete"), Category("success")]
        [TestCaseSource(typeof(DeleteBookDataProvider), nameof(DeleteBookDataProvider.DeleteValidBook))]
        public async Task DeleteBookSuccess(DeleteBookDto dto)
        {
            AddBookRequest addBookdata = new AddBookRequest(dto.OwnerId, dto.Isbn);
            await BookService.AddBookWithUnameAndPasswordAsync(addBookdata, dto.RequestingUsername, dto.RequestingPassword);

            var deleteBookResponse = await BookService.DeleteBookWithUnameAndPassAsync(dto.OwnerId, dto.Isbn, dto.RequestingUsername, dto.RequestingPassword);

            if (deleteBookResponse.StatusCode != HttpStatusCode.NoContent)
            {
                BookService.StoreUserToDeleteBookLater(dto.OwnerId, dto.RequestingUsername, dto.RequestingPassword);
            }
            deleteBookResponse.VerifyStatusCodeNoContent();
            deleteBookResponse.Content.Should().BeNullOrWhiteSpace();
        }

        [Test]
        [Category("delete"), Category("fail")]
        [TestCaseSource(typeof(DeleteBookDataProvider), nameof(DeleteBookDataProvider.DeleteValidBook))]
        public async Task DeleteBookUserDoesNotOwn(DeleteBookDto dto)
        {
            var deleteBookResponse = await BookService.DeleteBookWithUnameAndPassAsync(dto.OwnerId, dto.Isbn, dto.RequestingUsername, dto.RequestingPassword);
            deleteBookResponse.VerifyStatusCodeBadRequest();
            deleteBookResponse.VerifyErrorPayload(ErrorConst.DELETE_NOT_OWN_BOOK_CODE, ErrorConst.DELETE_NOT_OWN_BOOK_MSG);
        }

        [Test]
        [Category("delete"), Category("fail")]
        [TestCaseSource(typeof(DeleteBookDataProvider), nameof(DeleteBookDataProvider.DeleteBookNotFound))]
        public async Task DeleteBookIsbnNotFound(DeleteBookDto dto)
        {
            AddBookRequest addBookdata = new AddBookRequest(dto.OwnerId, dto.Isbn);
            await BookService.AddBookWithUnameAndPasswordAsync(addBookdata, dto.RequestingUsername, dto.RequestingPassword);

            var deleteBookResponse = await BookService.DeleteBookWithUnameAndPassAsync(dto.OwnerId, dto.Isbn, dto.RequestingUsername, dto.RequestingPassword);

            deleteBookResponse.VerifyStatusCodeBadRequest();
            deleteBookResponse.VerifyErrorPayload(ErrorConst.DELETE_NOT_OWN_BOOK_CODE, ErrorConst.DELETE_NOT_OWN_BOOK_MSG);
        }

        [Test]
        [Category("delete"), Category("fail")]
        [TestCaseSource(typeof(DeleteBookDataProvider), nameof(DeleteBookDataProvider.DeleteBookNotFoundUser))]
        public async Task DeleteBookUserIdNotFound(DeleteBookDto dto)
        {
            var deleteBookResponse = await BookService.DeleteBookWithUnameAndPassAsync(dto.OwnerId, dto.Isbn, dto.RequestingUsername, dto.RequestingPassword);

            deleteBookResponse.VerifyStatusCodeUnauthorized();
            deleteBookResponse.VerifyErrorPayload(ErrorConst.NOT_FOUND_USER_ID_CODE, ErrorConst.NOT_FOUND_USER_ID_MSG);
        }

        [Test]
        [Category("delete"), Category("fail")]
        [TestCaseSource(typeof(DeleteBookDataProvider), nameof(DeleteBookDataProvider.DeleteBookWrongUser))]
        public async Task DeleteBookDifferentUserId(DeleteBookDto dto)
        {
            var deleteBookResponse = await BookService.DeleteBookWithUnameAndPassAsync(dto.OwnerId, dto.Isbn, dto.RequestingUsername, dto.RequestingPassword);

            deleteBookResponse.VerifyStatusCodeUnauthorized();
            deleteBookResponse.VerifyErrorPayload(ErrorConst.NOT_FOUND_USER_ID_CODE, ErrorConst.NOT_AUTHORIZED_MSG);
        }

        [Test]
        [Category("delete"), Category("fail")]
        [TestCaseSource(typeof(DeleteBookDataProvider), nameof(DeleteBookDataProvider.NoAuthen))]
        public async Task DeleteBookNoAuthen(DeleteBookDto dto)
        {
            var deleteBookResponse = await BookService.DeleteBookWithUnameAndPassAsync(dto.OwnerId, dto.Isbn, dto.RequestingUsername, dto.RequestingPassword);

            deleteBookResponse.VerifyStatusCodeUnauthorized();
            deleteBookResponse.VerifyErrorPayload(ErrorConst.NOT_AUTHORIZED_CODE, ErrorConst.NOT_AUTHORIZED_MSG);
        }
    }
}