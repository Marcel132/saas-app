import { inject, Injectable, signal } from "@angular/core";
import { ContractApi } from "../../../core/services/contract-api";
import { PagedResponseModel } from "../../../core/models/paged-response-model";
import { PublicContractDto } from "../../main/models/response/public-contract-dto";
import { createRequestState } from "../../../core/utils/request-state";
import { createRequestPagedState } from "../../../core/utils/paged-helpers";
import { catchError, EMPTY, tap, throwError } from "rxjs";

@Injectable()

export class PublicStore {
  private readonly contractApi = inject(ContractApi);

  private readonly _requestState = createRequestState();
  private readonly _pagedRequest = createRequestPagedState();
  readonly requestState = this._requestState.state;
  readonly pagedRequest = this._pagedRequest.state;

  // Response data from getting contracts
  private readonly _pagedResponse = signal<PagedResponseModel<PublicContractDto> | null>(null);
  private readonly _contracts = signal<PublicContractDto[]>([]);
  readonly pagedResponse = this._pagedResponse.asReadonly();
  readonly contracts = this._contracts.asReadonly();


  readonly clearRequestState = this._requestState.clear;


  loadPublicContracts(force: boolean = false, page: number | null = null){
    const isPageChanging =
      page !== null && page > 0 && page !== this._pagedRequest.state().page;

    if (!force && !isPageChanging && this._contracts().length > 0) {
      return EMPTY;
    }

    if (isPageChanging) {
      this._pagedRequest.update((req) => ({ ...req, page }));
    }

    this._requestState.set('loading', 'Ładowanie ofert...');

    return this.contractApi.getPublicContracts(this.pagedRequest())
      .pipe(
        tap((res) => {
          if(!res.data) return;

          this._pagedResponse.set(res.data);
          this._contracts.set(res.data.items);

          this.clearRequestState();
        }),
        catchError((err) => {
          this._requestState.set('error', err?.error?.message ?? "Błąd pobierania kontrakót");
          return throwError(() => err);
        })
      )
  }

}
