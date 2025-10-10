import { HttpClient } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-main-layout',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './main-layout.html',
  styleUrl: './main-layout.css'
})
export class MainLayout {
  private http = inject(HttpClient);
  private router = inject(Router);

  logout() {
    this.http.get('/api/authentication/logout').subscribe({
      next: () => this.router.navigate(['/login'])
    })
  }
}
