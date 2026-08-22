import { Routes } from '@angular/router';
import { LandingComponent } from './landing/landing.component';
import { LoginComponent } from './auth/login.component';
import { RegisterComponent } from './auth/register.component';
import { SetupInterviewComponent } from './setup-interview/setup-interview.component';
import { InterviewRoom } from './interview-room/interview-room';
import { HrDashboard } from './hr-dashboard/hr-dashboard';
import { PricingComponent } from './pricing/pricing.component';
import { authGuard } from './auth/auth.guard';

import { AboutComponent } from './about/about.component';
import { ContactComponent } from './contact/contact.component';

export const routes: Routes = [
    { path: '', component: LandingComponent },
    { path: 'about', component: AboutComponent },
    { path: 'contact', component: ContactComponent },
    { path: 'login', component: LoginComponent },
    { path: 'register', component: RegisterComponent },
    { path: 'pricing', component: PricingComponent },
    { path: 'start', component: SetupInterviewComponent, canActivate: [authGuard] },
    { path: 'interview/:sessionId', component: InterviewRoom },
    { path: 'hr-dashboard', component: HrDashboard },
    { path: '**', redirectTo: '' }
];
