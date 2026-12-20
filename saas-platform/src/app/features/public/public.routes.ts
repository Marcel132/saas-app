import { Routes } from '@angular/router';
import { PublicStore } from './store/public.store';
import { guestGuard } from '@core/guards/guest-guard';

export const publicLayoutRoutes: Routes = [
  {
    path: '',
    providers: [PublicStore],
    children: [
      {
        path: '',
        canActivate: [guestGuard],
        loadComponent: () =>
          import('./pages/public-contracts-page/public-contracts-page')
          .then(pc => pc.PublicContractsPage)
      },
    ]
  },
]
