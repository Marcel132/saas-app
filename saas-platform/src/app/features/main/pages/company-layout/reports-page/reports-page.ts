import { Component, inject } from '@angular/core';
import { CompanyStore } from '../../../store/company.store';
import { Badge } from '../../../../../shared/ui/badge/badge';
import { DatePipe } from '@angular/common';

@Component({
  selector: 'app-reports-page',
  imports: [
    Badge,
    DatePipe
  ],
  templateUrl: './reports-page.html',
  styleUrl: './reports-page.scss',
})
export class ReportsPage {
  private readonly companyStore = inject(CompanyStore);
  readonly reports = this.companyStore.reports;

  ngOnInit(): void{
    if(this.reports().length != 0)
      return

    this.companyStore.loadReports()
      .subscribe();
  }

}
