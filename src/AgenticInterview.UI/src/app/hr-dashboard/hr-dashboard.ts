import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { InterviewStore } from '../state/interview.store';
import { IconComponent } from '../shared/icon/icon.component';

@Component({
  selector: 'app-hr-dashboard',
  standalone: true,
  imports: [CommonModule, IconComponent],
  templateUrl: './hr-dashboard.html',
  styleUrls: ['./hr-dashboard.css']
})
export class HrDashboard implements OnInit {

  public store = inject(InterviewStore);

  ngOnInit() {
    this.store.startSession('/hrhub');
  }

}
