import { Routes } from '@angular/router';

export const publicLayoutRoutes: Routes = [
  {
    path: '',
    redirectTo: '',
    pathMatch: "full"
  },
  {
    path: '',
    loadComponent: () =>
      import('./pages/public-contracts-page/public-contracts-page')
      .then(pc => pc.PublicContractsPage)
  }
]
