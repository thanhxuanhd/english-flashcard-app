import { Component } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-flashcard-form',
  imports: [ReactiveFormsModule],
  templateUrl: './flashcard-form.html'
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
