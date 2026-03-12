import { DataStorage } from "../../core/utils/data-storage";
import {
  testMain as test,
  requestMain as request,
  expectMain as expect,
} from "../../fixtures/main-fixture";
import { PhotoDto } from "../service/response-dto/photo-response-dto";

test.describe("Like photos", () => {
  test("Like photos successfully", async ({ photoService }) => {
    const response = await photoService.getRandomPhotos(3);
    expect(response.status()).toEqual(200);
    const body: PhotoDto[] = await response.json();

    const likedPhotoIds = body
      .map((photo) => photo.id)
      .filter((id): id is string => typeof id === "string");

    DataStorage.setData("likedPhotoIds", likedPhotoIds);

    for (const photo of body) {
      const postResponse = await photoService.likePhoto(photo.id);
      expect(postResponse.status()).toEqual(201);
    }
  });
});
