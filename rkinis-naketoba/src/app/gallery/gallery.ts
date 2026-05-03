import { Component, computed, inject, signal, effect, OnInit } from '@angular/core';
import { ProductService } from '../services/product.service';
import { ActivatedRoute, Router } from '@angular/router';
import { environment } from '../../environments/environment';
import { CommonModule } from '@angular/common';
import { Meta, Title } from '@angular/platform-browser';

@Component({
  selector: 'app-gallery',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './gallery.html',
  styleUrl: './gallery.scss'
})
export class Gallery implements OnInit {
  public productService = inject(ProductService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private titleService = inject(Title);
  private metaService = inject(Meta);

  private baseUrl = environment.apiUrl.replace('/api', '');

  // სიგნალები
  selectedCategory = signal<string>('ყველა');
  selectedImage = signal<any | null>(null);

  constructor() {
    // SEO ეფექტი
    effect(() => {
      const category = this.selectedCategory();
      const title = category === 'ყველა'
        ? 'რკინის ნაკეთობების გალერეა | Ironwork'
        : `${category} - ექსკლუზიური ხელნაკეთი ნაკეთობები`;

      this.titleService.setTitle(title);
      this.metaService.updateTag({
        name: 'description',
        content: `დაათვალიერეთ საუკეთესო ხარისხის ${category}. ხელნაკეთი რკინის კარები, ჭიშკრები და სხვა ნაკეთობები.`
      });
    });
  }

  ngOnInit(): void {
    // მონაცემების ჩატვირთვა სერვისის მეშვეობით (თუ ცარიელია)
    if (this.productService.products().length === 0) {
      this.productService.loadProducts();
    }

    // URL-ის კონტროლი
    this.route.params.subscribe(params => {
      const cat = params['category'];
      this.selectedCategory.set(cat ? decodeURIComponent(cat) : 'ყველა');
    });
  }

  // კატეგორიების სია (ავტომატური)
  categories = computed(() => {
    const cats = this.productService.products().map(p => p.category);
    return ['ყველა', ...new Set(cats)];
  });

  // სრულიად დამუშავებული პროდუქტები: ფილტრაცია + ნუმერაცია + ლინკის გასწორება
 filteredProducts = computed(() => {
  const category = this.selectedCategory();
  const allProducts = this.productService.products();

  const filtered = category === 'ყველა'
    ? allProducts
    : allProducts.filter(p => p.category === category);

  const counters: { [key: string]: number } = {};

  return filtered.map(item => {
    counters[item.category] = (counters[item.category] || 0) + 1;
    
    // 1. ვიღებთ მხოლოდ ფაილის სახელს (გაფართოების გარეშე)
    // 2. ვამატებთ .webp-ს, რადგან ბექენდი ყველაფერს ამ ფორმატში ინახავს
    let imageName = item.imageUrl.split('/').pop() || '';
    if (imageName.includes('.')) {
        imageName = imageName.substring(0, imageName.lastIndexOf('.')) + '.webp';
    }

    const fullImageUrl = `${this.baseUrl}/images/${imageName}`;

    return {
      ...item,
      imageUrl: fullImageUrl,
      customTitle: `${item.category} #${counters[item.category]}`
    };
  });
});
  setCategory(category: string) {
    const target = category === 'ყველა' ? ['/ჩვენი-ნამუშევრები'] : ['/ჩვენი-ნამუშევრები', category];
    this.router.navigate(target);
  }

  openImage(item: any) {
    this.selectedImage.set(item);
    document.body.style.overflow = 'hidden';
  }

  closeImage() {
    this.selectedImage.set(null);
    document.body.style.overflow = 'auto';
  }
}