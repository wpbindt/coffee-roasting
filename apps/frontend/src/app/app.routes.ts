import { Routes } from '@angular/router';
import { Home } from './home/home';
import { BeansList, Roasts } from '@coffee-roasting/roasting-frontend';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'roasters/:roasterId/roasts', component: Roasts },
  { path: 'roasters/:roasterId/beans', component: BeansList },
];
