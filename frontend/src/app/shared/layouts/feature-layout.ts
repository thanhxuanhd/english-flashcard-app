import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { FooterComponent } from '../footer/footer';
import { HeaderComponent } from '../header/header';

@Component({
  selector: 'app-feature-layout',
  imports: [RouterOutlet, HeaderComponent, FooterComponent],
  standalone: true,
  template: `
    <div
      class="liquid-bg min-h-screen flex flex-col text-text-on-glass selection:bg-primary-container selection:text-on-primary-container"
    >
      <app-header />
      <main class="flex-1 pt-16">
        <router-outlet />
      </main>
      <app-footer />
    </div>
  `,
})
export class FeatureLayoutComponent {}
