import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

import { ApiResponseModel } from '../models/api-response-model';
import { ApiEndpoints } from '../constants/api-endpoints';
import { EditContractDto } from '../../features/main/pages/company-layout/pages/contracts/models/edit-contract-dto';
import { AddContractDto } from '../../features/main/pages/company-layout/pages/contracts/models/add-contract-dto';
import { CompanyApplicationsDto } from '../../features/main/pages/company-layout/models/company-applications-dto';
import { PagedRequestModel } from '../models/paged-request-model';
import { PagedResponseModel } from '../models/paged-response-model';
import { PublicContractDto } from '../../features/public/models/public-contract-dto';
import { PentesterContractDto } from '../../features/main/pages/pentester-layout/models/open-contract-dto';
import { CompanyContractDto } from '../../features/main/pages/company-layout/models/company-contract-dto';
import { ContractDetailsDto } from '../../features/main/models/contract-details-dto';
import { PublicContractRequestParamsModel } from '../../features/public/models/public-contract-request-model';

@Injectable({
  providedIn: 'root',
})
export class ContractApi {
  private readonly http = inject(HttpClient);

  getPublicContracts(paramsReq: PublicContractRequestParamsModel) {
    let params = this.addParamsToPublicContractQuery(paramsReq);

    return this.http.get<ApiResponseModel<PagedResponseModel<PublicContractDto>>>(
      ApiEndpoints.contracts.public,
      { params }
    )
  }
  getPentesterContracts(paramsReq: PagedRequestModel) {
    let params = this.addDefaultParamsToQuery(paramsReq);

    return this.http.get<ApiResponseModel<PagedResponseModel<PentesterContractDto>>>(
      ApiEndpoints.contracts.open,
      { params }
    )
  }
  getCompanyContracts(paramsReq: PagedRequestModel) {
    let params = this.addDefaultParamsToQuery(paramsReq);

    return this.http.get<ApiResponseModel<PagedResponseModel<CompanyContractDto>>>(
      ApiEndpoints.contracts.company,
      { params }
    )
  }

  getContractDetailsById(contractId: number) {
    return this.http.get<ApiResponseModel<ContractDetailsDto>>(
      ApiEndpoints.contracts.byId(contractId)
    )
  }

  createContract(request: AddContractDto) {
    return this.http.post<ApiResponseModel<null>>(
      ApiEndpoints.contracts.create,
      request,
    )
  }
  updateContract(contractId: number, request: EditContractDto) {
    return this.http.patch<ApiResponseModel<null>>(
      ApiEndpoints.contracts.update(contractId),
      request,
    )
  }
  deleteContractSoft(contractId: number) {
    return this.http.patch<ApiResponseModel<null>>(
      ApiEndpoints.contracts.close(contractId),
      {},
    )
  }
  createApplication(contractId: number) {
    return this.http.post<ApiResponseModel<null>>(
      ApiEndpoints.contracts.apply(contractId),
      {},
    )
  }
  getContractApplications(contractId: number) {
    return this.http.get<ApiResponseModel<CompanyApplicationsDto[]>>(
      ApiEndpoints.contracts.applications(contractId),
    )
  }



  private addDefaultParamsToQuery(paramsRequest: PagedRequestModel) : HttpParams{
    let params = new HttpParams()
      .set('page', paramsRequest.page)
      .set('pageSize', paramsRequest.pageSize)

    const search = paramsRequest.search?.trim();

    if(search){
      params = params.set('search', search);
    }

    return params;
  }

  private addParamsToPublicContractQuery(paramsReq: PublicContractRequestParamsModel) : HttpParams{
    let params = new HttpParams()
      .set('page', paramsReq.page)
      .set('pageSize', paramsReq.pageSize)
      .set('orderBy', paramsReq.sortBy)

    const search = paramsReq.search?.trim();

    if(search){
      params = params.set('search', search)
    }

    return params
  }
}
