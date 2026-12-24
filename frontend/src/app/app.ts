import { HttpClient } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  imports: [RouterLink, RouterLinkActive, RouterOutlet],
  templateUrl: './app.html',
})
export class App {
  protected readonly demoMode = signal(false);

  constructor() {
    inject(HttpClient)
      .get<{ demoMode: boolean }>('/api/settings')
      .subscribe({
        next: (settings) => this.demoMode.set(settings.demoMode),
        error: () => {}, // Without this setting the banner stays hidden. The pages show their own errors.
      });
  }
}
