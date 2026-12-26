import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

import { ApiEndpoints } from '@core/constants/api-endpoints';
import { ApiResponseModel } from '@core/models/api-response-model';
import { CurrentUser } from '@core/models';


@Injectable({
  providedIn: 'root',
})
export class UserApi {

  private readonly http = inject(HttpClient);

  getCurrentUserProfile() {
    return this.http.get<ApiResponseModel<CurrentUser>>(
      ApiEndpoints.users.getCurrentUserProfile,
    )
  }

  getPentesterProfileById(userId: string){
    return this.http.get<ApiResponseModel<null>>(
      ApiEndpoints.users.getPentesterProfileById(userId)
    )
  }

  getCompanyProfileById(userId: string){
    return this.http.get<ApiResponseModel<null>>(
      ApiEndpoints.users.getCompanyProfileById(userId)
    )
  }

}
