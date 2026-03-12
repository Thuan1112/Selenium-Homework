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
    public class AddBookTest : BaseTest
    {
        [Test]
        [Category("add"), Category("success")]
        [TestCaseSource(typeof(AddBookDataProvider), nameof(AddBookDataProvider.AddValidBook))]
        public async Task AddBookSucccess(AddBookDto dto)
        {
            var token = await GetToken(dto.RequestingUsername, dto.RequestingPassword);

            BookService.DeleteAllBooksWithUnameAndPass(dto.OwnerId, dto.RequestingUsername, dto.RequestingPassword);

            BookService.StoreUserToDeleteBookLater(dto.OwnerId, dto.RequestingUsername, dto.RequestingPassword);

            AddBookRequest addBookdata = new AddBookRequest(dto.OwnerId, dto.Isbns);
            var addBookResponse = await BookService.AddBookWithTokenAsync(addBookdata, token);

            addBookResponse.VerifyStatusCodeCreated();
            addBookResponse.Data.Should().NotBeNull();

        }

        [Test]
        [Category("add"), Category("fail")]
        [TestCaseSource(typeof(AddBookDataProvider), nameof(AddBookDataProvider.AddValidBook))]
        public async Task AddDuplicateBookFail(AddBookDto dto)
        {
            AddBookRequest addBookdata = new AddBookRequest(dto.OwnerId, dto.Isbns);
            await BookService.AddBookWithUnameAndPasswordAsync(addBookdata, dto.RequestingUsername, dto.RequestingPassword);

            BookService.StoreUserToDeleteBookLater(dto.OwnerId, dto.RequestingUsername, dto.RequestingPassword);

            var addBookResponse = await BookService.AddBookWithUnameAndPasswordAsync(addBookdata, dto.RequestingUsername, dto.RequestingPassword);

            addBookResponse.VerifyStatusCodeBadRequest();
            addBookResponse.Data.Should().NotBeNull();
            addBookResponse.VerifyErrorPayload(ErrorConst.ADD_DUP_BOOK_CODE, ErrorConst.ADD_DUP_BOOK_MSG);
        }

        [Test]
        [Category("add"), Category("fail")]
        [TestCaseSource(typeof(AddBookDataProvider), nameof(AddBookDataProvider.AddBookNotFound))]
        public async Task AddBookNotFoundIsbnFail(AddBookDto dto)
        {
            AddBookRequest addBookdata = new AddBookRequest(dto.OwnerId, dto.Isbns);
            var addBookResponse = await BookService.AddBookWithUnameAndPasswordAsync(addBookdata, dto.RequestingUsername, dto.RequestingPassword);

            if (addBookResponse.StatusCode == HttpStatusCode.Created)
            {
                BookService.StoreUserToDeleteBookLater(dto.OwnerId, dto.RequestingUsername, dto.RequestingPassword);
            }

            addBookResponse.VerifyStatusCodeBadRequest();
            addBookResponse.Data.Should().NotBeNull();
            addBookResponse.VerifyErrorPayload(ErrorConst.ADD_NOT_FOUND_BOOK_CODE, ErrorConst.ADD_NOT_FOUND_BOOK_MSG);
        }

        [Test]
        [Category("add"), Category("fail")]
        [TestCaseSource(typeof(AddBookDataProvider), nameof(AddBookDataProvider.UserNotFound))]
        public async Task AddBookUserIdNotFoundFail(AddBookDto dto)
        {
            AddBookRequest addBookdata = new AddBookRequest(dto.OwnerId, dto.Isbns);

            var addBookResponse = await BookService.AddBookWithUnameAndPasswordAsync(addBookdata, dto.RequestingUsername, dto.RequestingPassword);

            if (addBookResponse.StatusCode == HttpStatusCode.Created)
            {
                BookService.StoreUserToDeleteBookLater(dto.OwnerId, dto.RequestingUsername, dto.RequestingPassword);
            }

            addBookResponse.VerifyStatusCodeUnauthorized();
            addBookResponse.Data.Should().NotBeNull();
            addBookResponse.VerifyErrorPayload(ErrorConst.NOT_FOUND_USER_ID_CODE, ErrorConst.NOT_FOUND_USER_ID_MSG);
        }

        [Test]
        [Category("add"), Category("fail")]
        [TestCaseSource(typeof(AddBookDataProvider), nameof(AddBookDataProvider.AddBookWrongUser))]
        public async Task AddBookDifferentUserFail(AddBookDto dto)
        {
            AddBookRequest addBookdata = new AddBookRequest(dto.OwnerId, dto.Isbns);

            var addBookResponse = await BookService.AddBookWithUnameAndPasswordAsync(addBookdata, dto.RequestingUsername, dto.RequestingPassword);

            if (addBookResponse.StatusCode == HttpStatusCode.Created)
            {
                BookService.StoreUserToDeleteBookLater(dto.OwnerId, dto.RequestingUsername, dto.RequestingPassword);
            }

            addBookResponse.VerifyStatusCodeUnauthorized();
            addBookResponse.Data.Should().NotBeNull();
            addBookResponse.VerifyErrorPayload(ErrorConst.NOT_AUTHORIZED_CODE, ErrorConst.NOT_AUTHORIZED_MSG);
        }

        [Test]
        [Category("add"), Category("fail")]
        [TestCaseSource(typeof(AddBookDataProvider), nameof(AddBookDataProvider.NoAuthen))]
        public async Task AddBookNoAuthenFail(AddBookDto dto)
        {
            AddBookRequest addBookdata = new AddBookRequest(dto.OwnerId, dto.Isbns);
            var addBookResponse = await BookService.AddBookWithUnameAndPasswordAsync(addBookdata, dto.RequestingUsername, dto.RequestingPassword);

            if (addBookResponse.StatusCode == HttpStatusCode.Created)
            {
                BookService.StoreUserToDeleteBookLater(dto.OwnerId, dto.RequestingUsername, dto.RequestingPassword);
            }

            addBookResponse.VerifyStatusCodeUnauthorized();
            addBookResponse.Data.Should().NotBeNull();
            addBookResponse.VerifyErrorPayload(ErrorConst.NOT_AUTHORIZED_CODE, ErrorConst.NOT_AUTHORIZED_MSG);
        }
    }
}