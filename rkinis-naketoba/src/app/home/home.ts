import { Component, inject, OnInit, computed } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ProductService } from '../services/product.service';

export type Category = 'ჭიშკარი' | 'მოაჯირი' | 'კარი' | 'გისოსი';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './home.html',
  styleUrl: './home.scss'
})
export class Home {

  private router = inject(Router);
  private productService = inject(ProductService);

  categories: Category[] = ['ჭიშკარი', 'მოაჯირი', 'კარი', 'გისოსი'];

  ngOnInit() {
    this.productService.loadProducts();
  }

  categoryCards = computed(() => {
  const products = this.productService.products();

  return this.categories.map((cat, i) => {
    const found = products.find(p => p.category === cat);

    let finalImageUrl = 'assets/placeholder.jpg';

    if (found?.imageUrl) {
      // 1. მოვაშოროთ ზედმეტი /images/ თუ ის უკვე წერია ბაზაში
      let path = found.imageUrl.replace('/images/', '');
      
      // 2. შევცვალოთ გაფართოება .webp-ით (რადგან დაადასტურე რომ ეს ფორმატი მუშაობს)
      path = path.replace(/\.(jpg|jpeg|png)$/i, '.webp');

      // 3. ავაწყოთ სრული URL
      const baseUrl = found.imageUrl.startsWith('http') ? '' : 'https://localhost:7119';
      finalImageUrl = `${baseUrl}/images/${path}`;
    }

    return {
      id: i + 1,
      name: cat,
      description: this.desc(cat),
      image: finalImageUrl
    };
  });
});

  // home.ts
navigateToCategory(categoryName: string) {
  // დარწმუნდი, რომ მისამართი ემთხვევა routes-ში გაწერილს
  this.router.navigate(['/ჩვენი-ნამუშევრები', categoryName]);
}

  private slugify(text: string): string {
    return text
      .toLowerCase()
      .trim()
      .replace(/\s+/g, '-');
  }

  private desc(cat: Category): string {
    const map: Record<Category, string> = {
      ჭიშკარი: 'ექსკლუზიური დიზაინი',
      მოაჯირი: 'სიმტკიცე და სტილი',
      კარი: 'უსაფრთხოების გარანტი',
      გისოსი: 'დაცული სივრცე'
    };
    return map[cat];
  }
}