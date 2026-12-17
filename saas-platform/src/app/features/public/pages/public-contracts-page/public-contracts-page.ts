import { Component, computed, inject, OnInit } from '@angular/core';
import { PublicStore } from '../../store/public.store';
import { UiContractCard } from '../../../../shared/ui/ui-contract-card/ui-contract-card';
import { Badge } from '../../../../shared/ui/badge/badge';
import { Message } from '../../../../shared/ui/message/message';
import { ContractStatus } from '../../../../shared/models/contract-status';
import { BadgeVariant } from '../../../../shared/models/badge-variant';
import { PublicContractDto } from '../../../main/models/response/public-contract-dto';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-public-contracts-page',
  imports: [
    UiContractCard,
    Badge,
    Message,
    RouterLink
],
  templateUrl:
    './public-contracts-page.html',
  styleUrl:
    './public-contracts-page.scss',
})
export class PublicContractsPage implements OnInit{
  private readonly store = inject(PublicStore);

  readonly contracts = this.store.contracts;
  readonly pagesResponse = this.store.pagedResponse;
  readonly requestState = this.store.requestState;

  readonly pages = computed(() => {
    const totalPages = this.store.pagedResponse()?.totalPages ?? 0

    return Array.from(
      { length: totalPages },
      (_, i) => i + 1
    )
  })
  readonly currentPage = computed(
    () => this.store.pagedResponse()?.page ?? 1
  );

  ngOnInit(): void {
    if(this.store.contracts().length == 0){
      this.store.loadPublicContracts().subscribe()
    }
  }

  loadOfferByPage(pageNumber: number) {
    this.store.loadPublicContracts(true, pageNumber)
      .subscribe()
  }


  STATUS_VARIANTS: Record<ContractStatus, BadgeVariant> = {
    Open: 'open',
    InProgress: 'in-progress',
    Cancelled: 'cancelled',
    Completed: 'completed'
  };
}
