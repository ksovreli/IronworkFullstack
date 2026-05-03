import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Gallery } from './gallery/gallery';
import { AboutUs } from './about-us/about-us';
import { Contact } from './contact/contact';
import { authGuard } from './auth-guard';
import { Login } from './login/login';
import { AdminDashboard } from './admin-dashboard/admin-dashboard';

export const routes: Routes = [
  { 
    path: '', 
    component: Home,
    title: 'მთავარი - რკინის ნაკეთობა' 
  },
  { 
    path: 'ჩვენი-ნამუშევრები/:category', 
    component: Gallery,
    title: 'ნამუშევრები - რკინის ნაკეთობა' 
  },
  { 
    path: 'ჩვენი-ნამუშევრები', 
    component: Gallery,
    title: 'ნამუშევრები - რკინის ნაკეთობა' 
  },
  {
    path: 'ჩვენს-შესახებ',
    component: AboutUs,
    title: 'ჩვენს შესახებ - რკინის ნაკეთობა'
  },
  { 
    path: 'კონტაქტი', 
    component: Contact,
    title: 'კონტაქტი - რკინის ნაკეთობა' 
  },

  // --- ადმინისტრაციის ნაწილი ---
  {
    path: 'iron-login',
    component: Login,
    title: 'შესვლა - რკინის ნაკეთობა'
  },
  {
    path: 'management-portal',
    component: AdminDashboard,
    canActivate: [authGuard],
    title: 'მართვის პანელი'
  },

  { 
    path: '**', 
    redirectTo: '', 
    pathMatch: 'full' 
  }
];