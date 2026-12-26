import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

import { ApiResponseModel } from '@core/models/api-response-model';
import { ApiEndpoints } from '@core/constants/api-endpoints';
import { UserApplicationDto } from '@features/main/pages/pentester-layout/models/application-dto';

@Injectable({
  providedIn: 'root',
})
export class ApplicationApi {
  private readonly http = inject(HttpClient)

  acceptApplication(applicationId: number) {
    return this.http.patch<ApiResponseModel<null>>(
      ApiEndpoints.applications.accept(applicationId),
      {},
    )
  }

  rejectApplication(applicationId: number) {
    return this.http.patch<ApiResponseModel<null>>(
      ApiEndpoints.applications.reject(applicationId),
      {},
    )
  }

  getApplications() {
    return this.http.get<ApiResponseModel<UserApplicationDto[]>>(
      ApiEndpoints.users.getCurrentUserApplications
    )
  }
}
