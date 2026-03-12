import { API_UNSPLASH_ENDPOINTS } from "../constant/endpoints";
import { APIClient } from "../core/api/api-client";
import { LOGIN_DATA } from "../test-data/login-data";

export class PhotoService {
  _client: APIClient;

  constructor(apiClient: APIClient) {
    this._client = apiClient;
  }

  async getRandomPhotos(count: number = 1) {
    return await this._client
      .setDefaultHeaders()
      .addAuthorizationHeader(LOGIN_DATA["valid_account_01"].accessToken)
      .get(API_UNSPLASH_ENDPOINTS.GET_RANDOM_PHOTOS, { count: count });
  }

  async likePhoto(id: string | undefined) {
    if (!id) throw new Error("Photo ID is undefined");
    const endpoint = API_UNSPLASH_ENDPOINTS.LIKE_PHOTO.replace("{id}", id);

    return await this._client
      .setDefaultHeaders()
      .addAuthorizationHeader(LOGIN_DATA["valid_account_01"].accessToken)
      .post(endpoint, null);
  }

  async unLikePhoto(id: string | undefined) {
    if (!id) throw new Error("Photo ID is undefined");
    const endpoint = API_UNSPLASH_ENDPOINTS.LIKE_PHOTO.replace("{id}", id);

    return await this._client
      .setDefaultHeaders()
      .addAuthorizationHeader(LOGIN_DATA["valid_account_01"].accessToken)
      .delete(endpoint);
  }
}
