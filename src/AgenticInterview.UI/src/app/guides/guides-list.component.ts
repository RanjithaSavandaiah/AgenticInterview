import { Component, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { IconComponent } from '../shared/icon/icon.component';
import { GUIDES, GuideArticle } from './guides-data';

@Component({
  selector: 'app-guides-list',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule, IconComponent],
  templateUrl: './guides-list.component.html',
  styleUrls: ['./guides-list.component.css']
})
export class GuidesListComponent {
  allGuides: GuideArticle[] = GUIDES;
  searchQuery = signal<string>('');
  selectedCategory = signal<string>('All');

  categories = ['All', 'Behavioral', 'System Design', 'Algorithms', 'AI Prep', '.NET & Backend', 'Frontend'];

  filteredGuides = computed(() => {
    const query = this.searchQuery().toLowerCase().trim();
    const cat = this.selectedCategory();

    return this.allGuides.filter(guide => {
      const matchesCat = cat === 'All' || guide.category === cat;
      const matchesQuery =
        !query ||
        guide.title.toLowerCase().includes(query) ||
        guide.summary.toLowerCase().includes(query) ||
        guide.tags.some(t => t.toLowerCase().includes(query));
      return matchesCat && matchesQuery;
    });
  });

  selectCategory(cat: string) {
    this.selectedCategory.set(cat);
  }
}
