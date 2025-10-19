import { Component, Input } from '@angular/core';
import { BeerListItem } from '../../models/beer-list-item';
import { CurrencyPipe } from '@angular/common';

@Component({
  selector: 'it6-beer-list-item',
  standalone: true,
  imports: [CurrencyPipe],
  templateUrl: './beer-list-item.component.html',
  styleUrl: './beer-list-item.component.scss'
})
export class BeerListItemComponent {
  @Input() beer!: BeerListItem;
}
