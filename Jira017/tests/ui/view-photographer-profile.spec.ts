import { LOGIN_DATA } from "../../test-data/login-data";
import { test, expect } from "./hooks";

test.describe("View photographer profile", () => {
  const user = LOGIN_DATA.valid_account_01;

  test("View photographer profile successfully", async ({
    basePage,
    homePage,
  }) => {
    const loginPage = await basePage.goToLoginPage();
    await loginPage.login(user);

    await homePage.ClickSecondPicture();
    await homePage.GoToPhotographerProfilePage();

    await homePage.verifyPhotographerProfileIsDisplayed();
  });
});
