import { Routes } from '@angular/router';

import { authGuard }
from './core/guards/auth-guard';

import {
  hrGuard,
  managerGuard
} from './core/guards/role-guard';

import { LoginComponent } from './features/auth/login/login';
import { MainLayout } from './layouts/main-layout/main-layout';
import { Dashboard } from './features/dashboard/dashboard/dashboard';
import { ApplyLeaveComponent }
from './features/leave-requests/apply-leave/apply-leave';
import { MyLeavesComponent }
from './features/leave-requests/my-leaves/my-leaves';
import { TeamRequests }
from './features/leave-requests/team-requests/team-requests';
import { AllRequests }
from './features/leave-requests/all-requests/all-requests';
import { AttendanceCalendar }
from './features/attendance/attendance-calendar/attendance-calendar';
import { BankHolidays }
from './features/bank-holidays/bank-holidays/bank-holidays';
import { AuditHistory }
from './features/audit/audit-history/audit-history';
import { UserList }
from './features/users/user-list/user-list';
import { Managers }
from './features/users/managers/managers';
import { LeaveTypes }
from './features/leave-types/leave-types/leave-types';
import { Reports }
from './features/reports/reports/reports';
import { Profile }
from './features/profile/profile/profile';

export const routes: Routes = [
  {
    path: 'login',
    component: LoginComponent
  },
  {
    path: '',
    component: MainLayout,
    canActivate: [authGuard],
    children: [
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      },
      {
        path: 'dashboard',
        component: Dashboard
      },
      {
        path: 'apply-leave',
        component: ApplyLeaveComponent
      },
      {
        path: 'my-leaves',
        component: MyLeavesComponent
      },
      {
        path: 'profile',
        component: Profile
      },
      {
        path: 'calendar',
        component: AttendanceCalendar
      },
      {
        path: 'attendance-calendar',
        redirectTo: 'calendar',
        pathMatch: 'full'
      },
      {
        path: 'team-requests',
        component: TeamRequests,
        canActivate: [managerGuard]
      },
      {
        path: 'pending-leaves',
        redirectTo: 'team-requests',
        pathMatch: 'full'
      },
      {
        path: 'users',
        component: UserList,
        canActivate: [hrGuard]
      },
      {
        path: 'managers',
        component: Managers,
        canActivate: [hrGuard]
      },
      {
        path: 'leave-types',
        component: LeaveTypes,
        canActivate: [hrGuard]
      },
      {
        path: 'bank-holidays',
        component: BankHolidays,
        canActivate: [hrGuard]
      },
      {
        path: 'hr-requests',
        component: AllRequests,
        canActivate: [hrGuard]
      },
      {
        path: 'all-requests',
        redirectTo: 'hr-requests',
        pathMatch: 'full'
      },
      {
        path: 'reports',
        component: Reports,
        canActivate: [hrGuard]
      },
      {
        path: 'audit-history',
        component: AuditHistory,
        canActivate: [hrGuard]
      },
      {
        path: 'leaves/pending',
        redirectTo: 'team-requests',
        pathMatch: 'full'
      }
    ]
  },
  {
    path: '**',
    redirectTo: 'login'
  }
];
