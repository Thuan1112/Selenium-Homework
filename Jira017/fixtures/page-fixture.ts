import { test } from "@playwright/test";
import { LoginPage } from "../page-object/login-page";
import { BasePage } from "../page-object/base-page";
import { HomePage } from "../page-object/home-page";
import { ProfilePage } from "../page-object/profile-page";

export type PageFixtureType = {
  loginPage: LoginPage;
  basePage: BasePage;
  profilePage: ProfilePage;
  homePage: HomePage;
};

type ExtendParams = Parameters<typeof test.extend<PageFixtureType>>;

export const pageFixture: ExtendParams[0] = {
  basePage: async ({}, use) => {
    await use(new BasePage());
  },
  loginPage: async ({}, use) => {
    await use(new LoginPage());
  },
  homePage: async ({}, use) => {
    await use(new HomePage());
  },
  profilePage: async ({}, use) => {
    await use(new ProfilePage());
  },
};
