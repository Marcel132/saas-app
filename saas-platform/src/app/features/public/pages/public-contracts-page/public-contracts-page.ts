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
