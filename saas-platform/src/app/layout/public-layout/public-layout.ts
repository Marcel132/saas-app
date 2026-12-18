import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';

import { UiTopbar } from '../../shared/ui/ui-topbar/ui-topbar';

@Component({
  selector: 'app-public-layout',
  imports: [
    RouterOutlet,
    RouterLink,
    UiTopbar
],
  templateUrl: './public-layout.html',
  styleUrl: './public-layout.scss',
})
export class PublicLayout {

}
