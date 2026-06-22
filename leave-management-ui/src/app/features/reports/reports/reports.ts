import { Component, OnInit, inject }
from '@angular/core';

import { CommonModule }
from '@angular/common';

import { finalize } from 'rxjs';

import { ChartConfiguration } from 'chart.js';

import { BaseChartDirective }
from 'ng2-charts';

import { DashboardService }
from '../../../core/services/dashboard';

import { ReportingDashboard }
from '../../../core/models/reporting-dashboard';

@Component({
  selector: 'app-reports',
  imports: [CommonModule, BaseChartDirective],
  templateUrl: './reports.html',
})
export class Reports implements OnInit {

  reports: ReportingDashboard | null = null;
  loading = false;
  error = '';

  leavesByMonthChart: ChartConfiguration<'bar'>['data'] = {
    labels: [],
    datasets: [{
      label: 'Leave Requests',
      data: [],
      backgroundColor: '#0d6efd'
    }]
  };

  leavesByDepartmentChart: ChartConfiguration<'bar'>['data'] = {
    labels: [],
    datasets: [{
      label: 'Leave Requests',
      data: [],
      backgroundColor: '#198754'
    }]
  };

  approvalRateChart: ChartConfiguration<'doughnut'>['data'] = {
    labels: ['Approved', 'Rejected'],
    datasets: [{
      data: [0, 0],
      backgroundColor: ['#198754', '#dc3545']
    }]
  };

  leaveTypeChart: ChartConfiguration<'bar'>['data'] = {
    labels: [],
    datasets: [{
      label: 'Requests',
      data: [],
      backgroundColor: '#fd7e14'
    }]
  };

  barChartOptions: ChartConfiguration<'bar'>['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        display: false
      }
    },
    scales: {
      y: {
        beginAtZero: true,
        ticks: {
          stepSize: 1
        }
      }
    }
  };

  doughnutChartOptions: ChartConfiguration<'doughnut'>['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        position: 'bottom'
      }
    }
  };

  private dashboardService = inject(DashboardService);

  ngOnInit(): void {
    this.loadReports();
  }

  loadReports(): void {
    this.loading = true;
    this.error = '';

    this.dashboardService
      .getReports()
      .pipe(
        finalize(() => {
          this.loading = false;
        })
      )
      .subscribe({
        next: data => {
          this.reports = data;
          this.buildCharts(data);
        },
        error: err => {
          this.error =
            err.error?.message
            ?? err.error?.Message
            ?? 'Unable to load reports';
        }
      });
  }

  private buildCharts(data: ReportingDashboard): void {
    this.leavesByMonthChart = {
      labels: data.leavesByMonth.map(x => x.label),
      datasets: [{
        label: 'Leave Requests',
        data: data.leavesByMonth.map(x => x.count),
        backgroundColor: '#0d6efd'
      }]
    };

    this.leavesByDepartmentChart = {
      labels: data.leavesByDepartment.map(x => x.label),
      datasets: [{
        label: 'Leave Requests',
        data: data.leavesByDepartment.map(x => x.count),
        backgroundColor: '#198754'
      }]
    };

    this.approvalRateChart = {
      labels: ['Approved', 'Rejected'],
      datasets: [{
        data: [
          data.approvedRequests,
          data.rejectedRequests
        ],
        backgroundColor: ['#198754', '#dc3545']
      }]
    };

    this.leaveTypeChart = {
      labels: data.leavesByType.map(x => x.label),
      datasets: [{
        label: 'Requests',
        data: data.leavesByType.map(x => x.count),
        backgroundColor: '#fd7e14'
      }]
    };
  }
}
