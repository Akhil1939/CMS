import { Injectable } from '@angular/core';
import { RestaurantConfigInterface } from '../models/restaurant-config.interface';

@Injectable({
  providedIn: 'root'
})
export class RestaurantService {
  private config: RestaurantConfigInterface = {
    RESTAURANT_ID: 1,
    RESTAURANT_NAME: 'Cafe Hangout',
    RESTAURANT_LOGO_URL: '/CafeImages/cafe1.png',
    RESTAURANT_START_TIME: '10:00',
    RESTAURANT_END_TIME: '22:00',
    RESTURANT_DUFFER_TIME_MINUTES: 15
  };

  getConfig(): RestaurantConfigInterface {
    return this.config;
  }

  updateConfig(newConfig: Partial<RestaurantConfigInterface>): void {
    this.config = { ...this.config, ...newConfig };
  }
}
