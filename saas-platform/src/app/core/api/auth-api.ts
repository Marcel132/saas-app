import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';


import { ApiEndpoints } from '@core/constants/api-endpoints';
import { ApiResponseModel } from '@core/models/api-response-model';

import { LoginRequest, RegisterCompanyRequest, RegisterPentesterRequest,  } from '@core/models'
@Injectable({
  providedIn: 'root',
})
export class AuthApi {
  private readonly http = inject(HttpClient)

  login(request: LoginRequest) {
    return this.http.post<ApiResponseModel<null>>(
      ApiEndpoints.auth.login,
      request,
    )
  }

  registerPentester(request: RegisterPentesterRequest) {
    return this.http.post<ApiResponseModel<null>>(
      ApiEndpoints.auth.registerPentester,
      request
    )
  }
  registerCompany(request: RegisterCompanyRequest) {
    return this.http.post<ApiResponseModel<null>>(
      ApiEndpoints.auth.registerCompany,
      request
    )
  }

  refreshToken() {
    return this.http.post<ApiResponseModel<null>>(
      ApiEndpoints.auth.refreshToken,
      {},
    )
  }

  logout() {
    return this.http.post<ApiResponseModel<null>>(
      ApiEndpoints.auth.logout,
      {},
    )
  }
}
