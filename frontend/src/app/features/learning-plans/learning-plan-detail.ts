import { Component, signal } from '@angular/core';

type CardStatus = 'not-started' | 'in-progress' | 'mastered';

interface AssignedItem {
  id: string;
  title: string;
  type: 'category' | 'flashcard';
  status: CardStatus;
  nextReviewDate: string;
}

@Component({
  selector: 'app-learning-plan-detail',
  templateUrl: './learning-plan-detail.html'
})
export class LearningPlanDetailComponent {
  planName = signal('30-Day Verb Challenge');
  startDate = signal('Aug 1, 2026');
  endDate = signal('Aug 30, 2026');

  items = signal<AssignedItem[]>([
    { id: 'i1', title: 'Everyday Verbs', type: 'category', status: 'in-progress', nextReviewDate: 'Aug 24, 2026' },
    { id: 'i2', title: 'to run', type: 'flashcard', status: 'mastered', nextReviewDate: 'Sep 2, 2026' },
    { id: 'i3', title: 'to eat', type: 'flashcard', status: 'mastered', nextReviewDate: 'Sep 1, 2026' },
    { id: 'i4', title: 'to speak', type: 'flashcard', status: 'in-progress', nextReviewDate: 'Aug 25, 2026' },
    { id: 'i5', title: 'Phrasal Verbs', type: 'category', status: 'not-started', nextReviewDate: '—' },
    { id: 'i6', title: 'to sleep', type: 'flashcard', status: 'not-started', nextReviewDate: '—' },
  ]);

  countByStatus(status: CardStatus): number {
    return this.items().filter((item) => item.status === status).length;
  }

  statusLabel(status: CardStatus): string {
    switch (status) {
      case 'not-started':
        return 'Not Started';
      case 'in-progress':
        return 'In Progress';
      case 'mastered':
        return 'Mastered';
    }
  }

  addFlashcards(): void {
    console.log('Add flashcards clicked');
  }
}
