import { BasePage } from "./base-page";
import { ProfilePage } from "./profile-page";
import { Element, LocatorType } from "../core/element/element";

export class HomePage {
  secondPicture: Element;
  avtIcon: Element;
  viewProfileButton: Element;
  avatarImage: Element;
  photographerName: Element;
  emailButton: Element;
  moreActionsButton: Element;
  introductionText: Element;
  photosTab: Element;
  likesTab: Element;
  collectionsTab: Element;
  profileIcon: Element;

  constructor() {
    this.secondPicture = new Element(
      ".AE2it > div:nth-of-type(2) figure:nth-of-type(1)"
    );
    this.avtIcon = new Element("div.Pgpa9 > span > a > div > div > img");
    this.viewProfileButton = new Element("View profile", LocatorType.TEXT, {
      exact: true,
    });
    this.avatarImage = new Element(
      "div[data-testid = 'users-route']  div.GyubQ  img"
    );
    this.photographerName = new Element("div.gifuD");
    this.emailButton = new Element("a[title *='Message']");
    this.moreActionsButton = new Element("button[aria-label *='More Actions']");
    this.introductionText = new Element("div.dM4Rz");
    this.photosTab = new Element("[data-testid='user-nav-link-photos']");
    this.likesTab = new Element("[data-testid='user-nav-link-likes']");
    this.collectionsTab = new Element(
      "[data-testid='user-nav-link-collections']"
    );
    this.profileIcon = new Element("img[alt*='Avatar of user']");
  }

  async GoToPhotographerProfilePage(): Promise<HomePage> {
    await this.avtIcon.hover();
    await this.viewProfileButton.waitForElementToBeVisible();
    await this.viewProfileButton.click();
    return new HomePage();
  }

  async ClickSecondPicture() {
    await this.secondPicture.click();
    await this.avtIcon.waitForElementToBeVisible();
  }

  async verifyPhotographerProfileIsDisplayed(): Promise<void> {
    await this.avatarImage.waitForElementToBeVisible();
    await this.photographerName.waitForElementToBeVisible();
    await this.emailButton.waitForElementToBeVisible();
    await this.moreActionsButton.waitForElementToBeVisible();
    await this.introductionText.waitForElementToBeVisible();
    await this.photosTab.waitForElementToBeVisible();
    await this.likesTab.waitForElementToBeVisible();
    await this.collectionsTab.waitForElementToBeVisible();
  }

  async GoToProfilePage(): Promise<ProfilePage> {
    await this.profileIcon.click();
    await this.viewProfileButton.waitForElementToBeVisible();
    await this.viewProfileButton.click();
    return new ProfilePage();
  }
}
