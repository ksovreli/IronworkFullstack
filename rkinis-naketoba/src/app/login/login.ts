import { Component, inject, signal, OnInit, PLATFORM_ID } from '@angular/core'; // დაამატე PLATFORM_ID
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from '../../environments/environment';
import { FormsModule } from '@angular/forms';
import { CommonModule, isPlatformBrowser } from '@angular/common';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.scss'
})
export class Login implements OnInit {
  private http = inject(HttpClient);
  private router = inject(Router);
  // სწორი ინექცია:
  private platformId = inject(PLATFORM_ID); 
  
  credentials = { username: '', password: '' };
  isLoading = signal(false);
  errorMessage = signal('');

  ngOnInit() {
    // ვამოწმებთ, რომ კოდი მხოლოდ ბრაუზერში გაეშვას
    if (isPlatformBrowser(this.platformId)) {
      const savedToken = localStorage.getItem('token');
      if (savedToken) {
        this.router.navigate(['/management-portal']);
      }
    }
  }

  onLogin() {
    if (!this.credentials.username || !this.credentials.password) {
      this.errorMessage.set('გთხოვთ შეავსოთ ყველა ველი');
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set('');

    this.http.post<{token: string}>(`${environment.apiUrl}/auth/login`, this.credentials)
      .subscribe({
        next: (res) => {
          // ტოკენის შენახვა მხოლოდ ბრაუზერის შემთხვევაში
          if (isPlatformBrowser(this.platformId)) {
            localStorage.setItem('token', res.token);
            this.router.navigate(['/management-portal']);
          }
        },
        error: (err) => {
          this.isLoading.set(false);
          if (err.status === 401) {
            this.errorMessage.set('მონაცემები არასწორია');
          } else {
            this.errorMessage.set('სერვერთან კავშირი ვერ დამყარდა');
          }
        }
      });
  }
}