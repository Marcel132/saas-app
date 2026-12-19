import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { PublicStore } from '../../store/public.store';
import { UiContractCard } from '../../../../shared/ui/ui-contract-card/ui-contract-card';
import { UiBadge } from '../../../../shared/ui/ui-badge/ui-badge';
import { UiMessage } from '../../../../shared/ui/ui-message/ui-message';
import { ContractStatus } from '../../../../shared/models/contract-status';
import { BadgeVariant } from '../../../../shared/models/badge-variant';
import { RouterLink } from '@angular/router';
import { ContractSortOption, INITIAL_PUBLIC_CONTRACT_REQUEST, PublicContractRequestParamsModel } from '../../models/public-contract-request-model';
import { UiSortingList } from '../../../../shared/ui/ui-sorting-list/ui-sorting-list';
import { UiSearch } from '../../../../shared/ui/ui-search/ui-search';

@Component({
  selector: 'app-public-contracts-page',
  imports: [
    UiContractCard,
    UiBadge,
    UiMessage,
    RouterLink,
    UiSortingList,
    UiSearch
],
  templateUrl:
    './public-contracts-page.html',
  styleUrl:
    './public-contracts-page.scss',
})
export class PublicContractsPage implements OnInit{
  private readonly store = inject(PublicStore);

  readonly contracts = this.store.contracts;
  readonly pagedResponse = this.store.pagedResponse;
  readonly requestState = this.store.requestState;

  readonly sortOptions = Object.values(ContractSortOption);

  readonly currentPage = signal<number>(1)
  readonly searchQuery = signal('');
  readonly sortBy = signal<ContractSortOption>(INITIAL_PUBLIC_CONTRACT_REQUEST.sortBy)

  readonly pages = computed(() => {
    const totalPages = this.pagedResponse()?.totalPages ?? 0

    return Array.from(
      { length: totalPages },
      (_, i) => i + 1
    )
  })
  readonly params = computed<PublicContractRequestParamsModel>(() => ({
    page: this.currentPage(),
    pageSize: INITIAL_PUBLIC_CONTRACT_REQUEST.pageSize,
    search: this.searchQuery().trim() || null,
    sortBy: this.sortBy(),
  }));
  protected readonly STATUS_VARIANTS: Record<ContractStatus, BadgeVariant> = {
    Open: 'open',
    InProgress: 'in-progress',
    Cancelled: 'cancelled',
    Completed: 'completed'
  };


  ngOnInit(): void {
    if(this.store.contracts().length == 0){
      this.store.loadPublicContracts(this.params())
      .subscribe()
    } else {
      this.currentPage.set(this.pagedResponse()?.page ?? 1);
    }
  }

  loadOfferByPage(pageNumber: number) {
    this.currentPage.set(pageNumber);
    this.store.loadPublicContracts(this.params(), true)
    .subscribe()
  }

  sendRequest(){
    this.currentPage.set(1);
    this.store.loadPublicContracts(this.params(), true)
      .subscribe()
  }

  onSortChange(value: ContractSortOption): void {
    this.sortBy.set(value);
    this.sendRequest()
  }
}
