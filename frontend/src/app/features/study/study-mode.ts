import { Component, computed, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

interface StudyCard {
  id: string;
  front: string;
  translation: string;
  pronunciation: string;
}

interface LearningPlanOption {
  id: string;
  name: string;
}

@Component({
  selector: 'app-study-mode',
  imports: [FormsModule],
  templateUrl: './study-mode.html',
  styles: [
    `
      :host {
        display: block;
      }
    `,
  ],
})
export class StudyModeComponent {
  cards = signal<StudyCard[]>([
    { id: 'c1', front: 'to run', translation: 'correr', pronunciation: '/rʌn/' },
    { id: 'c2', front: 'to eat', translation: 'comer', pronunciation: '/iːt/' },
    { id: 'c3', front: 'to speak', translation: 'hablar', pronunciation: '/spiːk/' },
    { id: 'c4', front: 'to sleep', translation: 'dormir', pronunciation: '/sliːp/' },
    { id: 'c5', front: 'to write', translation: 'escribir', pronunciation: '/raɪt/' },
  ]);

  currentIndex = signal(0);
  isFlipped = signal(false);
  correctCount = signal(0);
  incorrectCount = signal(0);
  notesOpen = signal(false);
  notes = signal<string[]>(['Remember the irregular past tense form.']);
  newNote = '';

  learningPlans = signal<LearningPlanOption[]>([
    { id: 'plan-1', name: '30-Day Verb Challenge' },
    { id: 'plan-2', name: 'Business English Sprint' },
    { id: 'plan-3', name: 'Travel Ready' },
  ]);
  selectedPlanId = '';

  currentCard = computed(() => this.cards()[this.currentIndex()]);
  cardsLeft = computed(() => this.cards().length - this.currentIndex());
  progressPercent = computed(() => (this.currentIndex() / this.cards().length) * 100);

  toggleFlip(): void {
    this.isFlipped.set(!this.isFlipped());
  }

  markKnown(): void {
    this.correctCount.update((n) => n + 1);
    this.advance();
  }

  markUnknown(): void {
    this.incorrectCount.update((n) => n + 1);
    this.advance();
  }

  private advance(): void {
    this.isFlipped.set(false);
    if (this.currentIndex() < this.cards().length - 1) {
      this.currentIndex.update((i) => i + 1);
    }
  }

  addNote(): void {
    const trimmed = this.newNote.trim();
    if (!trimmed) {
      return;
    }
    this.notes.update((list) => [...list, trimmed]);
    this.newNote = '';
  }
}
