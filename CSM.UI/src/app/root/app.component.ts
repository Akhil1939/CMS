import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { AuthLayout } from '../layout/auth-layout/auth-layout';

interface WeatherForecast {
  date: string;
  temperatureC: number;
  temperatureF: number;
  summary: string;
}

@Component({
    selector: 'app-root',
    imports: [AuthLayout],
    templateUrl: './app.component.html',
    styleUrl: './app.component.scss',
})

export class AppComponent implements OnInit {
  public forecasts: WeatherForecast[] = [];

  constructor(private http: HttpClient) {}

  ngOnInit() {
    this.getForecasts();
  }

  getForecasts() {
    this.http.get<WeatherForecast[]>('/weatherforecast').subscribe(
      (result) => {
        this.forecasts = result;
      },
      (error) => {
        console.error(error);
      }
    );
  }

  title = 'dm.client';
}
