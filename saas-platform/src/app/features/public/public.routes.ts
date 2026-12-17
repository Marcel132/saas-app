import { Routes } from '@angular/router';
import { PublicStore } from './store/public.store';

export const publicLayoutRoutes: Routes = [
  {
    path: '',
    providers: [PublicStore],
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./pages/public-contracts-page/public-contracts-page')
          .then(pc => pc.PublicContractsPage)
      },
    ]
  },
]
