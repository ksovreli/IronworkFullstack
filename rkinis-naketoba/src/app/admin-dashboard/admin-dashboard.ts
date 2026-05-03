import { inject, Component, OnInit, signal, PLATFORM_ID } from '@angular/core';
import { ProductService } from '../services/product.service';
import { FormsModule } from '@angular/forms';
import { CommonModule, isPlatformBrowser } from '@angular/common';
import { environment } from '../../environments/environment';
import { Router } from '@angular/router';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.scss',
})
export class AdminDashboard implements OnInit {
  public productService = inject(ProductService);
  private router = inject(Router);
  private platformId = inject(PLATFORM_ID);
  private baseUrl = environment.apiUrl.replace('/api', '');

  newProduct = { category: 'ჭიშკარი' };
  selectedFile: File | null = null;
  previewUrl = signal<string | null>(null);
  
  // შეტყობინების სისტემა
  statusMessage = signal<{ text: string; type: 'success' | 'error' } | null>(null);

  ngOnInit() {
    if (isPlatformBrowser(this.platformId)) {
      const token = localStorage.getItem('token');
      if (!token) {
        this.router.navigate(['/iron-login']);
        return;
      }
      this.productService.loadProducts();
    }
  }

  onFileSelected(event: any) {
    const file = event.target.files[0];
    if (file) {
      this.selectedFile = file;
      const reader = new FileReader();
      reader.onload = (e) => this.previewUrl.set(e.target?.result as string);
      reader.readAsDataURL(file);
    }
  }

  onUpload() {
    if (!this.selectedFile) return;

    const payload = {
      title: this.newProduct.category,
      category: this.newProduct.category
    };

    this.productService.addProduct(payload, this.selectedFile).subscribe({
      next: () => {
        this.showStatus('ნამუშევარი წარმატებით დაემატა', 'success');
        this.resetForm();
        this.productService.loadProducts(); // სიის განახლება
      },
      error: () => this.showStatus('ატვირთვა ვერ მოხერხდა', 'error')
    });
  }

  onDelete(id: number) {
    if (confirm('ნამდვილად გსურთ წაშლა?')) {
      this.productService.deleteProduct(id).subscribe({
        next: () => this.showStatus('წარმატებით წაიშალა', 'success'),
        error: () => this.showStatus('წაშლისას დაფიქსირდა შეცდომა', 'error')
      });
    }
  }

  private showStatus(text: string, type: 'success' | 'error') {
    this.statusMessage.set({ text, type });
    setTimeout(() => this.statusMessage.set(null), 3000);
  }

  private resetForm() {
    this.selectedFile = null;
    this.previewUrl.set(null);
    const fileInput = document.getElementById('fileInput') as HTMLInputElement;
    if (fileInput) fileInput.value = '';
  }

  getImageUrl(imageUrl: string): string {
    if (!imageUrl) return '';
    let fileName = imageUrl.replace('/images/', '');
    const lastDotIndex = fileName.lastIndexOf('.');
    fileName = lastDotIndex !== -1 ? fileName.substring(0, lastDotIndex) + '.webp' : fileName + '.webp';
    return `${this.baseUrl}/images/${fileName}`;
  }

  triggerFileInput() {
    document.getElementById('fileInput')?.click();
  }

  logout() {
    if (isPlatformBrowser(this.platformId)) {
      localStorage.removeItem('token');
      this.router.navigate(['/iron-login']);
    }
  }
}