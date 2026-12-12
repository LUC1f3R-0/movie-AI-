import { Component, inject, OnInit } from '@angular/core';
import { AuthService } from '../../services/auth-service';

@Component({
  imports: [],
  selector: 'app-dashboard',
  styleUrl: './dashboard.css',
  templateUrl: './dashboard.html',
})
export class Dashboard implements OnInit
{
  private readonly authService = inject(AuthService);
  
  ngOnInit(): void {
    console.log("Dashboard initialized");
  
    this.authService.me().subscribe({
      next: user => {
        console.log("Response:", user);
        console.log("Signal:", this.authService.currentUser());
      },
      error: error => {
        console.error("Authentication failed:", error);
      }
    });
  }
}
