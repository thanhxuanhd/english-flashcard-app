import { Component } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-flashcard-form',
  imports: [ReactiveFormsModule],
  template: `
    <div class="min-h-screen bg-gray-50 px-4 py-8 sm:px-8">
      <div class="max-w-2xl mx-auto bg-white rounded-xl shadow-sm border border-gray-100 p-6 sm:p-8">
        <h1 class="text-2xl font-bold text-gray-900 mb-1">Add Flashcard</h1>
        <p class="text-sm text-gray-500 mb-6">Fill in the details below and add one or more translations.</p>

        <form [formGroup]="form" (ngSubmit)="submit()" class="space-y-5">
          <div>
            <label class="block text-sm font-medium text-gray-700 mb-1">Front text</label>
            <input
              type="text"
              formControlName="front"
              placeholder="e.g. to run"
              class="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-transparent"
            />
          </div>

          <div>
            <label class="block text-sm font-medium text-gray-700 mb-1">Pronunciation</label>
            <input
              type="text"
              formControlName="pronunciation"
              placeholder="e.g. /rʌn/"
              class="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-transparent"
            />
          </div>

          <div>
            <label class="block text-sm font-medium text-gray-700 mb-1">Notes</label>
            <textarea
              formControlName="notes"
              rows="3"
              placeholder="Usage notes, example sentences, etc."
              class="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-transparent resize-none"
            ></textarea>
          </div>

          <div>
            <div class="flex items-center justify-between mb-2">
              <label class="block text-sm font-medium text-gray-700">Translations</label>
              <button
                type="button"
                (click)="addTranslation()"
                class="inline-flex items-center gap-1 text-sm font-medium text-indigo-600 hover:text-indigo-700"
              >
                <span class="text-base leading-none">+</span> Add Translation
              </button>
            </div>

            <div formArrayName="translations" class="space-y-3">
              @for (group of translations.controls; track group; let i = $index) {
                <div [formGroupName]="i" class="flex items-start gap-2 bg-gray-50 border border-gray-200 rounded-lg p-3">
                  <input
                    type="text"
                    formControlName="languageCode"
                    placeholder="es"
                    maxlength="5"
                    class="w-16 rounded-lg border border-gray-300 px-2 py-2 text-sm text-center focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-transparent"
                  />
                  <input
                    type="text"
                    formControlName="text"
                    placeholder="Translation text"
                    class="flex-1 rounded-lg border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-transparent"
                  />
                  <label class="flex items-center gap-1.5 px-2 py-2 text-xs text-gray-600 whitespace-nowrap">
                    <input
                      type="radio"
                      name="primaryTranslation"
                      [checked]="group.value.isPrimary"
                      (change)="setPrimary(i)"
                      class="h-4 w-4 text-indigo-600 focus:ring-indigo-500"
                    />
                    Primary
                  </label>
                  <button
                    type="button"
                    (click)="removeTranslation(i)"
                    [disabled]="translations.length === 1"
                    class="rounded-lg border border-red-200 text-red-600 text-xs font-medium px-3 py-2 hover:bg-red-50 transition disabled:opacity-40 disabled:cursor-not-allowed"
                  >
                    Remove
                  </button>
                </div>
              }
            </div>
          </div>

          <div class="flex gap-3 pt-2">
            <button
              type="submit"
              class="flex-1 rounded-lg bg-indigo-600 text-white font-semibold py-2.5 text-sm hover:bg-indigo-700 transition"
            >
              Save Flashcard
            </button>
            <button
              type="button"
              class="flex-1 rounded-lg border border-gray-300 text-gray-700 font-semibold py-2.5 text-sm hover:bg-gray-50 transition"
            >
              Cancel
            </button>
          </div>
        </form>
      </div>
    </div>
  `,
})
export class FlashcardFormComponent {
  private readonly fb = new FormBuilder();

  form: FormGroup = this.fb.group({
    front: ['', Validators.required],
    pronunciation: [''],
    notes: [''],
    translations: this.fb.array([this.createTranslationGroup('es', 'correr', true)]),
  });

  get translations(): FormArray {
    return this.form.get('translations') as FormArray;
  }

  private createTranslationGroup(languageCode = '', text = '', isPrimary = false) {
    return this.fb.group({
      languageCode: [languageCode, Validators.required],
      text: [text, Validators.required],
      isPrimary: [isPrimary],
    });
  }

  addTranslation(): void {
    this.translations.push(this.createTranslationGroup());
  }

  removeTranslation(index: number): void {
    if (this.translations.length === 1) {
      return;
    }
    const wasPrimary = this.translations.at(index).value.isPrimary;
    this.translations.removeAt(index);
    if (wasPrimary && this.translations.length > 0) {
      this.translations.at(0).patchValue({ isPrimary: true });
    }
  }

  setPrimary(index: number): void {
    this.translations.controls.forEach((group, i) => {
      group.patchValue({ isPrimary: i === index });
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    console.log('Flashcard submitted', this.form.value);
  }
}
