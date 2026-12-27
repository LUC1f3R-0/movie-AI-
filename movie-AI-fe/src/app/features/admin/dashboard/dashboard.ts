import { Component, inject, OnInit } from '@angular/core';
import { AdminService } from '../admin-service';
import { RouterLink } from '@angular/router';

@Component({
  imports: [RouterLink],
  selector: 'app-dashboard',
  styleUrl: './dashboard.css',
  templateUrl: './dashboard.html',
})
export class Dashboard implements OnInit{

  private readonly adminService = inject(AdminService);

  ngOnInit(): void {
    this.adminService.getAllContent().subscribe({
      next: (response) => {
        
      },

      error: (err) => {
        
      }
      
    });
  
    
  };

  // this.adminService.createContent().subscribe({
  //   next: (response) => {
      
  //   },
  //   error: (err) => {
    
  //   }
  // });
}
