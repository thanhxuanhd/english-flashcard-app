import { Component, signal } from '@angular/core';

interface Category {
  id: string;
  name: string;
  description: string;
  cardCount: number;
  colorClass: string;
}

@Component({
  selector: 'app-category-list',
  templateUrl: './category-list.html',
})
export class CategoryListComponent {
  categories = signal<Category[]>([
    {
      id: 'cat-1',
      name: 'Everyday Verbs',
      description: 'Common verbs used in daily conversations.',
      cardCount: 42,
      colorClass: 'bg-indigo-500',
    },
    {
      id: 'cat-2',
      name: 'Business English',
      description: 'Vocabulary for meetings, emails, and negotiations.',
      cardCount: 28,
      colorClass: 'bg-emerald-500',
    },
    {
      id: 'cat-3',
      name: 'Travel Phrases',
      description: 'Handy phrases for airports, hotels, and restaurants.',
      cardCount: 35,
      colorClass: 'bg-amber-500',
    },
    {
      id: 'cat-4',
      name: 'Idioms & Expressions',
      description: 'Colorful idioms native speakers use often.',
      cardCount: 19,
      colorClass: 'bg-rose-500',
    },
    {
      id: 'cat-5',
      name: 'Academic Vocabulary',
      description: 'Words frequently found in essays and lectures.',
      cardCount: 51,
      colorClass: 'bg-sky-500',
    },
    {
      id: 'cat-6',
      name: 'Phrasal Verbs',
      description: 'Two- and three-word verbs with tricky meanings.',
      cardCount: 24,
      colorClass: 'bg-violet-500',
    },
  ]);

  createCategory(): void {
    console.log('Create category clicked');
  }

  editCategory(category: Category): void {
    console.log('Edit category', category);
  }

  deleteCategory(category: Category): void {
    this.categories.update((list) => list.filter((c) => c.id !== category.id));
  }
}
