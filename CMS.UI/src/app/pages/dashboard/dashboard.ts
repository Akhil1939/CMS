import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { ApiResponse } from '../../shared/models/api-response.interface';
import { DashboardResponseInterface } from './models';
import { CommonModule } from '@angular/common';
import { NgChartsModule } from 'ng2-charts';
import { ChartConfiguration, ChartOptions } from 'chart.js';
import { RestaurantConfigInterface } from '../../shared/models/restaurant-config.interface';
import { RestaurantService } from '../../shared/services/restaurant-service';
import { API_ENDPOINT_CONSTANTS } from '../../shared/constants';
import { TimeFormatService } from '../../shared/services/time-format-service';
import { GenericTable } from '../../shared/components/generic-table/generic-table';
import { TABLE_COLUMN } from './constants';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-dashboard',
  imports: [CommonModule, NgChartsModule, GenericTable],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard implements OnInit {
  private http = inject(HttpClient);
  private timeFormatService = inject(TimeFormatService);
  private restaurantService = inject(RestaurantService);
  private toastrService = inject(ToastrService);
  dashboardData!: DashboardResponseInterface;
  tableColumns = TABLE_COLUMN;
  resturantInfo!: RestaurantConfigInterface;

  public barChartOptions: ChartOptions<'bar'> = {
    responsive: true,
    plugins: {
      legend: { display: false },
      title: { display: true, text: 'Top Rated Menu Items' }
    },
    scales: {
      y: {
        beginAtZero: true,
        title: { display: true, text: 'Average Rating' }
      }
    }
  };

  public barChartData: ChartConfiguration<'bar'>['data'] = {
    labels: [],
    datasets: [
      {
        data: [],
        backgroundColor: ['#0d6efd', '#198754', '#ffc107', '#dc3545', '#6f42c1'],
        borderRadius: 6
      }
    ]
  };

  ngOnInit(): void {
    this.GetDashboardData();
  }

  private GetDashboardData() {
    this.resturantInfo = this.restaurantService.getConfig();
    this.http.get<ApiResponse<DashboardResponseInterface>>(`${API_ENDPOINT_CONSTANTS.DASHBOARD.GET}?restaurantId=${this.resturantInfo.RESTAURANT_ID}`).subscribe({
      next: (res) => {
        this.dashboardData = res.data
        console.log("Dashboard Data - ",this.dashboardData);
        if (this.dashboardData.bookedTableDatas) {
          this.formatBookingTime();
        }
        this.loadChart();
      },
      error: () => this.toastrService.success('Error fetching dashboard data')
    })
  }

  private formatBookingTime() {
    this.dashboardData.bookedTableDatas = this.dashboardData.bookedTableDatas.map(table => ({
      ...table,
      startTime: this.timeFormatService.transform(table.startTime, '12hr'),
      endTime: this.timeFormatService.transform(table.endTime, '12hr'),
    }))
  }

  private loadChart() {
    if (!this.dashboardData?.topRatedMenuItems) return;

    this.barChartData = {
      labels: this.dashboardData.topRatedMenuItems.map(x => x.name),
      datasets: [
        {
          data: this.dashboardData.topRatedMenuItems.map(x => x.averageRating),
          backgroundColor: ['#0d6efd', '#198754', '#ffc107', '#dc3545', '#6f42c1'],
          borderRadius: 6
        }
      ]
    };
  }
}
