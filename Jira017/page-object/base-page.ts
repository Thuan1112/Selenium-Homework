import { BrowserManagement } from "../core/browser/browser-managment";
import { Element, LocatorType } from "../core/element/element";
import { Page } from "@playwright/test";
import { LoginPage } from "./login-page";
import { ProfilePage } from "./profile-page";
import { WEB_UNSPLASH_ENDPOINTS } from "../constant/endpoints";
import { HomePage } from "./home-page";

export class BasePage {
  page(): Page {
    return BrowserManagement.page;
  }

  async goToHomePage(): Promise<HomePage> {
    await this.page().goto(WEB_UNSPLASH_ENDPOINTS.DEFAULT);
    return new HomePage();
  }

  async goToProfilePage(username: string): Promise<ProfilePage> {
    await this.page().goto(`${WEB_UNSPLASH_ENDPOINTS.DEFAULT}/@${username}`);
    return new ProfilePage();
  }

  async goToLikedPhotosPage(username: string): Promise<ProfilePage> {
    await this.page().goto(
      `${WEB_UNSPLASH_ENDPOINTS.DEFAULT}/@${username}/likes`
    );
    return new ProfilePage();
  }

  async goToLoginPage(): Promise<LoginPage> {
    await this.page().goto(WEB_UNSPLASH_ENDPOINTS.LOGIN);
    return new LoginPage();
  }
}
