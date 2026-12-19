import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { ApiEndpoints } from '../constants/api-endpoints';
import { ApiResponseModel } from '../models/api-response-model';
import { PentesterReportDto } from '../../features/main/pages/pentester-layout/models/pentester-report-dto';
import { CompanyReportDto } from '../../features/main/pages/company-layout/models/company-report-dto';
import { CreateRequestDto } from '../../features/main/pages/company-layout/pages/contracts/models/create-request-dto';

@Injectable({
  providedIn: 'root',
})
export class ReportApi {
  private readonly http = inject(HttpClient);

  getPentesterReports() {
    return this.http.get<ApiResponseModel<PentesterReportDto[]>>(
      ApiEndpoints.reports.getPentester
    )
  }
  getCompanyReports() {
    return this.http.get<ApiResponseModel<CompanyReportDto[]>>(
      ApiEndpoints.reports.getCompany
    )
  }
  createRequest(dto: CreateRequestDto) {
    return this.http.post<ApiResponseModel<null>>(
      ApiEndpoints.reports.create,
      dto
    )
  }
}
