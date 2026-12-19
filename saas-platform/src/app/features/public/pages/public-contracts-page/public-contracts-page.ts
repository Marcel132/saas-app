import { Component, computed, inject, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';

import { PublicStore } from '@features/public/store/public.store';
import { UiBadge, UiMessage, UiSortingList, UiSearch, UiContractCard } from '@shared/ui';
import { ContractSortOption } from '@features/public/models/public-contract-request-model';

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
  readonly params = this.store.params;

  readonly sortOptions = Object.values(ContractSortOption);
  readonly pages = computed(() => {
    const totalPages = this.pagedResponse()?.totalPages ?? 0

    return Array.from(
      { length: totalPages },
      (_, i) => i + 1
    )
  })

  ngOnInit(): void {
    if(this.store.contracts().length === 0){
      this.store.loadPublicContracts(this.params())
      .subscribe()
    }
  }

  onSearchChange(value: string): void{
    this.store.updateParams({ search: value });
  }

  onSearchSubmit(): void {
    const cleaned = this.params().search?.trim() || null;
    this.store.updateParams({ search: cleaned, page: 1})
    this.store.loadPublicContracts(this.params(), true)
      .subscribe();
  }

  onSortByChange(sortBy: ContractSortOption): void {
    const cleaned = this.params().search?.trim() || null;
    this.store.updateParams({ sortBy, search: cleaned, page: 1 })
    this.store.loadPublicContracts(this.params(), true)
      .subscribe();
  }

  loadOfferByPage(page: number): void {
    this.store.updateParams({ page })
    this.store.loadPublicContracts(this.params(), true)
    .subscribe()
  }
}
