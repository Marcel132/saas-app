import { Routes } from '@angular/router';
import { inject } from '@angular/core';


import { roleGuard } from '@core/guards/role-guard';
import { AuthStore } from '../auth/store/auth.store';
import { RoleTypeValues } from '../auth/models/constants/role-type.const';
import { PentesterApplicationStore } from './store/pentester-application.store';
import { PentesterStore } from './store/pentester.store';
import { CompanyStore } from './store/company.store';
import { CompanyApplicationStore } from './store/company-application.store';

export const mainLayoutRoutes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: () => {
      const role = inject(AuthStore).currentUser()?.role.toLowerCase();
      return role ? `/app/${role}/dashboard` : '/auth/login';
    }
  },
  {
    path: 'company',
    canActivate: [roleGuard(RoleTypeValues.Company)],
    providers: [
      CompanyStore,
      CompanyApplicationStore
    ],
    loadComponent: () =>
      import('./pages/company-layout/company-layout')
        .then(c => c.CompanyLayout),
    children: [
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      },
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./pages/company-layout/pages/dashboard-page/dashboard-page')
            .then(x => x.DashboardPage)
      },
      {
        path: 'assignments',
        loadComponent: () =>
          import('./pages/company-layout/pages/assignments-page/assignments-page')
            .then(x => x.AssignmentsPage)
      },
      {
        path: 'contracts',
        loadComponent: () =>
          import('./pages/company-layout/pages/contracts/pages/contracts-page/contracts-page')
        .then(x => x.ContractsPage),
      },
      {
        path: 'contracts/add',
        loadComponent: () =>
          import('./pages/company-layout/pages/contracts/pages/add-contract-page/add-contract-page')
            .then(x => x.AddContractPage)
      },
      {
        path: 'profile',
        loadComponent: () =>
          import('./pages/company-layout/pages/profile-page/profile-page')
            .then(x => x.ProfilePage)
      },
      {
        path: 'reports',
        loadComponent: () =>
          import('./pages/company-layout/pages/reports-page/reports-page')
            .then(x => x.ReportsPage)
      },
      {
        path: 'settings',
        loadComponent: () =>
          import('./pages/company-layout/pages/settings-page/settings-page')
            .then(x => x.SettingsPage)
      },
      {
        path: 'contracts/:id/edit',
        loadComponent: () =>
          import('./pages/company-layout/pages/contracts/pages/edit-contract-page/edit-contract-page')
            .then(x => x.EditContractPage)
      },
      {
        path: 'contracts/:id/applications',
        loadComponent: () =>
          import('./pages/company-layout/pages/application-page/application-page')
            .then(x => x.ApplicationPage)
      },
      {
        path: 'contracts/:id/requests/create',
        loadComponent: () =>
          import('./pages/company-layout/pages/contracts/pages/add-request-page/add-request-page')
            .then(x => x.AddRequestPage)
      },
    ]
  },
  {
    path: 'pentester',
    canActivate: [roleGuard(RoleTypeValues.Pentester)],
    providers: [
      PentesterStore,
      PentesterApplicationStore
    ],
    loadComponent: () =>
      import('./pages/pentester-layout/pentester-layout')
        .then(p => p.PentesterLayout),
    children: [
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      },
      {
        path: 'offers',
        loadComponent: () =>
          import('./pages/pentester-layout/pages/offers-page/offers-page')
            .then(x => x.OffersPage)
      },
      {
        path: 'applications',
        loadComponent: () =>
          import('./pages/pentester-layout/pages/applications-page/applications-page')
            .then(x => x.ApplicationsPage)
      },
      {
        path: 'contracts',
        loadComponent: () =>
          import('./pages/pentester-layout/pages/contracts-page/contracts-page')
            .then(x => x.ContractsPage)
      },
      {
        path: 'profile',
        loadComponent: () =>
          import('./pages/pentester-layout/pages/profile-page/profile-page')
        .then(x => x.ProfilePage)
      },
      {
        path: 'reports',
        loadComponent: () =>
          import('./pages/pentester-layout/pages/reports-page/reports-page')
        .then(x => x.ReportsPage)
      },
      {
        path: 'settings',
        loadComponent: () =>
          import('./pages/pentester-layout/pages/settings-page/settings-page')
        .then(x => x.SettingsPage)
      },
      {
        path: 'offers/:id',
        loadComponent: () =>
          import('./pages/pentester-layout/pages/offers-details-page/offers-details-page')
            .then(x => x.OffersDetailsPage)
      }
    ]
  }
]
