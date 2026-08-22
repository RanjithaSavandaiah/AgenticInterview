import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { IconComponent } from '../shared/icon/icon.component';

@Component({
  selector: 'app-contact',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, IconComponent],
  templateUrl: './contact.component.html',
  styleUrls: ['./contact.component.css']
})
export class ContactComponent {
  name = '';
  email = '';
  subject = 'general';
  message = '';
  submitted = signal(false);
  isSubmitting = signal(false);

  async onSubmit() {
    this.isSubmitting.set(true);
    // Simulate sending (in production, this would POST to an API or use a free service like Formspree)
    await new Promise(resolve => setTimeout(resolve, 1200));
    this.isSubmitting.set(false);
    this.submitted.set(true);
  }
}
