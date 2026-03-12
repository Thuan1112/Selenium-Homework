import { DataStorage } from "../../core/utils/data-storage";
import { LOGIN_DATA } from "../../test-data/login-data";
import { test, expect } from "./hooks";

test.describe("View list of liked photos", () => {
  const user = LOGIN_DATA.valid_account_01;

  test("List of liked photos is displayed correctly", async ({
    basePage,
    homePage,
    profilePage,
  }) => {
    const loginPage = await basePage.goToLoginPage();
    await loginPage.login(user);

    await homePage.GoToProfilePage();

    const username = await profilePage.getUsername();
    await basePage.goToLikedPhotosPage(username);

    const numberOfLikes = await profilePage.getNumberOfLikes();
    const numberOfDisplayedLikedPhotos =
      await profilePage.getNumberOfDisplayedLikedPhotos();

    expect(numberOfDisplayedLikedPhotos).toBe(numberOfLikes);
  });

  test.afterEach(async ({ photoService }) => {
    const likedPhotoIds: string[] = DataStorage.getData("likedPhotoIds");

    if (likedPhotoIds && likedPhotoIds.length > 0) {
      for (const photoId of likedPhotoIds) {
        await photoService.unLikePhoto(photoId);
      }
    }
  });
});
