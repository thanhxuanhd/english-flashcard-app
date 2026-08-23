import { Component, signal } from '@angular/core';

interface Flashcard {
  id: string;
  front: string;
  primaryTranslation: string;
  pronunciation: string;
}

@Component({
  selector: 'app-flashcard-list',
  templateUrl: './flashcard-list.html',
})
export class FlashcardListComponent {
  flashcards = signal<Flashcard[]>([
    { id: 'card-1', front: 'to run', primaryTranslation: 'correr', pronunciation: '/rʌn/' },
    { id: 'card-2', front: 'to eat', primaryTranslation: 'comer', pronunciation: '/iːt/' },
    { id: 'card-3', front: 'to speak', primaryTranslation: 'hablar', pronunciation: '/spiːk/' },
    { id: 'card-4', front: 'to sleep', primaryTranslation: 'dormir', pronunciation: '/sliːp/' },
    { id: 'card-5', front: 'to write', primaryTranslation: 'escribir', pronunciation: '/raɪt/' },
    { id: 'card-6', front: 'to listen', primaryTranslation: 'escuchar', pronunciation: '/ˈlɪsən/' },
  ]);

  addFlashcard(): void {
    console.log('Add flashcard clicked');
  }

  editFlashcard(card: Flashcard): void {
    console.log('Edit flashcard', card);
  }

  deleteFlashcard(card: Flashcard): void {
    this.flashcards.update((list) => list.filter((c) => c.id !== card.id));
  }
}
