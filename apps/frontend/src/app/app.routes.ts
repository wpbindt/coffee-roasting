import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Roasts } from './roasts/roasts';
import { BeansList } from './beans/beans-list';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'roasters/:roasterId/roasts', component: Roasts },
  { path: 'roasters/:roasterId/beans', component: BeansList },
];
