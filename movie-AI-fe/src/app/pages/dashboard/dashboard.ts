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
    console.log("runs");
  }
}
