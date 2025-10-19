import { Component, Input } from '@angular/core';

@Component({
  selector: 'it6-beer-images-grid',
  standalone: true,
  imports: [],
  templateUrl: './beer-images-grid.component.html',
  styleUrl: './beer-images-grid.component.scss'
})
export class BeerImagesGridComponent {
  @Input() images: string[] = [];
}
