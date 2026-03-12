import { test } from "@playwright/test";
import { APIClient } from "../core/api/api-client";
import { PhotoService } from "../Service/photo-service";
import { API_UNSPLASH_ENDPOINTS } from "../constant/endpoints";

export type APIFixtureType = {
  photoService: PhotoService;
};

type ExtendParams = Parameters<typeof test.extend<APIFixtureType>>;

export const apiFixture: ExtendParams[0] = {
  photoService: [
    async ({}, use) => {
      await use(
        new PhotoService(
          await new APIClient(API_UNSPLASH_ENDPOINTS.BASE_URL).init()
        )
      );
    },
    { scope: "test" },
  ],
};
