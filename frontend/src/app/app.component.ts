import { Component, inject } from '@angular/core';
import { MatIconRegistry } from '@angular/material/icon';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  template: '<router-outlet />',
})
export class AppComponent {
  constructor() {
    // Los iconos salen de node_modules para funcionar sin internet (RNF-10).
    inject(MatIconRegistry).setDefaultFontSetClass('material-symbols-outlined');
  }
}
