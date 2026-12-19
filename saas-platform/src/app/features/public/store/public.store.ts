import { computed, inject, Injectable, signal } from "@angular/core";
import { ContractApi } from "../../../core/services/contract-api";
import { PagedResponseModel } from "../../../core/models/paged-response-model";
import { PublicContractDto } from "../../main/models/response/public-contract-dto";
import { createRequestState } from "../../../core/utils/request-state";
import { catchError, EMPTY, tap, throwError } from "rxjs";
import { INITIAL_PUBLIC_CONTRACT_REQUEST, PublicContractRequestParamsModel } from "../models/public-contract-request-model";

@Injectable()

export class PublicStore {
  private readonly contractApi = inject(ContractApi);

  private readonly _requestState = createRequestState();
  private readonly _params = signal<PublicContractRequestParamsModel>(INITIAL_PUBLIC_CONTRACT_REQUEST);

  readonly requestState = this._requestState.state;
  readonly params = this._params.asReadonly();

  // Response data from getting contracts
  private readonly _pagedResponse = signal<PagedResponseModel<PublicContractDto> | null>(null);
  private readonly _contracts = signal<PublicContractDto[]>([]);

  readonly pagedResponse = this._pagedResponse.asReadonly();
  readonly contracts = this._contracts.asReadonly();

  readonly clearRequestState = this._requestState.clear;

  updateParams(patch: Partial<PublicContractRequestParamsModel>) : void {
    this._params.update(current => ({...current, ...patch}));
  }


  loadPublicContracts( params: PublicContractRequestParamsModel = this._params(), force = false){
    const normalizedParams: PublicContractRequestParamsModel = {
      ...params,
      page: params.page > 0 ? params.page : 1,
      search: params.search?.trim() || null,
    };

    const prev = this._params();
    const isSameQuery =
      prev.page === normalizedParams.page &&
      prev.pageSize === normalizedParams.pageSize &&
      prev.search === normalizedParams.search &&
      prev.sortBy === normalizedParams.sortBy;

    if (!force && isSameQuery && this._contracts().length > 0) {
      return EMPTY;
    }

    this._params.set(normalizedParams);
    this._requestState.set('loading', 'Ładowanie ofert...');

    return this.contractApi.getPublicContracts(this.params())
      .pipe(
        tap((res) => {
          if(!res.data) return;

          this._pagedResponse.set(res.data);
          this._contracts.set(res.data.items);
          this.clearRequestState();
        }),
        catchError((err) => {
          this._requestState.set('error', err?.error?.message ?? "Błąd pobierania kontraktów");
          return throwError(() => err);
        })
      )
  }

}
