import { LOGIN_DATA } from "../../test-data/login-data";
import { test, expect } from "./hooks";

test.describe("Update profile", () => {
  const user = LOGIN_DATA.valid_account_01;

  test("Update profile successfully", async ({
    basePage,
    homePage,
    profilePage,
  }) => {
    const loginPage = await basePage.goToLoginPage();
    await loginPage.login(user);

    await homePage.GoToProfilePage();

    const newUsername = `auto_user_${Date.now()}`;
    await profilePage.updateUsername(newUsername);

    await basePage.goToProfilePage(newUsername);

    const expectedFullName = LOGIN_DATA.valid_account_01.fullName;
    const actualFullName = await profilePage.getFullName();

    expect(actualFullName.trim()).toBe(expectedFullName);
  });
});
