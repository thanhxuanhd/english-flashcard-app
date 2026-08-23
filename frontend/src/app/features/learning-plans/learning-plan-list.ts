import { Component, signal } from '@angular/core';

interface LearningPlan {
  id: string;
  name: string;
  startDate: string;
  endDate: string;
  progressPercent: number;
}

@Component({
  selector: 'app-learning-plan-list',
  templateUrl: './learning-plan-list.html'
})
export class LearningPlanListComponent {
  plans = signal<LearningPlan[]>([
    { id: 'plan-1', name: '30-Day Verb Challenge', startDate: 'Aug 1, 2026', endDate: 'Aug 30, 2026', progressPercent: 62 },
    { id: 'plan-2', name: 'Business English Sprint', startDate: 'Jul 15, 2026', endDate: 'Sep 15, 2026', progressPercent: 34 },
    { id: 'plan-3', name: 'Travel Ready', startDate: 'Jun 1, 2026', endDate: 'Jun 30, 2026', progressPercent: 100 },
    { id: 'plan-4', name: 'Idiom Mastery', startDate: 'Aug 10, 2026', endDate: 'Oct 10, 2026', progressPercent: 8 },
  ]);

  createPlan(): void {
    console.log('Create plan clicked');
  }
}
