import { inject, PLATFORM_ID } from '@angular/core';
import { Router } from '@angular/router';
import { isPlatformBrowser } from '@angular/common';

export const authGuard = () => {
  const router = inject(Router);
  const platformId = inject(PLATFORM_ID);

  // თუ სერვერზე ვართ, ნებას ვრთავთ გაგრძელდეს (ბრაუზერი მიხედავს მერე)
  if (!isPlatformBrowser(platformId)) {
    return true; 
  }

  const token = localStorage.getItem('token');

  if (token) {
    return true;
  } else {
    router.navigate(['/iron-login']);
    return false;
  }
};