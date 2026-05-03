import { Injectable, signal, inject, PLATFORM_ID } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Product } from '../models/product.model';
import { finalize, tap, Observable } from 'rxjs';
import { isPlatformBrowser } from '@angular/common';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private http = inject(HttpClient);
  private platformId = inject(PLATFORM_ID);
  
  // ბაზის URL: დარწმუნდი რომ environment.apiUrl არის "http://localhost:xxxx/api"
  private apiUrl = `${environment.apiUrl}/product`; 

  // სიგნალები სტეიტის მართვისთვის
  products = signal<Product[]>([]);
  isLoading = signal<boolean>(false);

  /**
   * ავტორიზაციის ჰედერების მომზადება
   */
  private getAuthHeaders(): HttpHeaders {
    let headers = new HttpHeaders();
    if (isPlatformBrowser(this.platformId)) {
      const token = localStorage.getItem('token');
      if (token) {
        headers = headers.set('Authorization', `Bearer ${token}`);
      }
    }
    return headers;
  }

  /**
   * ყველა პროდუქტის წამოღება და სიგნალში ჩაწერა
   */
  loadProducts(): void {
    if (!isPlatformBrowser(this.platformId)) return; 

    this.isLoading.set(true);
    this.http.get<Product[]>(this.apiUrl)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (data) => this.products.set(data),
        error: (err) => console.error('ერორი ჩატვირთვისას:', err)
      });
  }

  /**
   * ახალი პროდუქტის დამატება (POST)
   * იყენებს FormData-ს ფაილის გადასაცემად
   */
 addProduct(productData: any, file: File) {
  const formData = new FormData();
  formData.append('Title', productData.title);
  formData.append('Category', productData.category);
  formData.append('ImageFile', file); // სახელი უნდა ემთხვეოდეს C# DTO-ს ველს

  return this.http.post(this.apiUrl, formData);
}
  /**
   * პროდუქტის წაშლა (DELETE)
   */
  deleteProduct(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`, {
      headers: this.getAuthHeaders()
    }).pipe(
      tap(() => {
        // სიგნალიდან ამოშლა რეალურ დროში (UI განახლება)
        this.products.update(prev => prev.filter(p => p.id !== id));
      })
    );
  }
}