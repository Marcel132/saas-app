import { Component, inject, signal } from '@angular/core';
import { CompanyStore } from '../../../store/company.store';
import { UiBadge } from '../../../../../shared/ui/ui-badge/ui-badge';
import { DatePipe } from '@angular/common';
import { ReportRequestDto } from '../../../models/report-request-dto';

@Component({
  selector: 'app-reports-page',
  imports: [
    UiBadge,
    DatePipe
  ],
  templateUrl: './reports-page.html',
  styleUrl: './reports-page.scss',
})
export class ReportsPage {
  private readonly companyStore = inject(CompanyStore);
  readonly reports = this.companyStore.reports;
  readonly reportsWithSlots = this.companyStore.reportsWithSlots
  showRequests = signal(new Set<number>());

  ngOnInit(): void {
    if (this.reports().length != 0)
      return

    this.companyStore.loadReports()
      .subscribe();
  }


  onEditRequest(reportId: number, data: ReportRequestDto){
    return;
  }

  onCreateRequest(reportId: number, contractId: number, slotNumber: number){
    return;
  }


  toggleRequests(id: number) {
    this.showRequests.update(current => {
      const next = new Set(current);

      if (next.has(id))
        next.delete(id)
      else
        next.add(id)

      return next
    })
  }
  isExpanded(reportId: number) {
    return this.showRequests().has(reportId);
  }

}
