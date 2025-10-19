import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { BeerListItemComponent } from './components/beer-list-item/beer-list-item.component';
import { BeerImagesGridComponent } from './components/beer-images-grid/beer-images-grid.component';
import { BeerListItem } from './models/beer-list-item';
import { BeerApiService } from './services/beer-api.service';

@Component({
  selector: 'it6-root',
  standalone: true,
  imports: [CommonModule, BeerListItemComponent, BeerImagesGridComponent],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit {
  beers: BeerListItem[] = [];
  images: string[] = [];

  isListView = true;
  isFilterActive = false;
  isSortActive = true;

  sortOrder: 'asc' | 'desc' = 'asc';

  isLoading = false;

  beerApiService: BeerApiService = inject(BeerApiService);

  ngOnInit(): void {
    this.loadBeers();
  }

  /**
   * Loads the Beers from the Backend API
   */
  loadBeers(): void {
    this.isLoading = true;

    const maxPricePerLiter = this.isFilterActive ? 2.0 : undefined;

    if (this.isListView) {
      this.beerApiService.getBeers('price', this.sortOrder, maxPricePerLiter)
        .subscribe({
          next: (beers) => {
            this.beers = beers;
            this.isLoading = false;
          },
          error: (error) => {
            console.error('Error loading beers:', error);
            this.isLoading = false;
          }
        });
    } else {
      this.beerApiService.getBeerImages('price', this.sortOrder, maxPricePerLiter)
        .subscribe({
          next: (images) => {
            this.images = images;
            this.isLoading = false;
          },
          error: (error) => {
            console.error('Error loading images:', error);
            this.isLoading = false;
          }
        })
    }
  }

  /**
   * Toggles the View from ListView to ImageView
   */
  toggleView(): void {
    this.isListView = !this.isListView;
    this.loadBeers();
  }

  /**
   * Toggles sorting from asc to desc or vice versa
   */
  toggleSort(): void {
    this.isSortActive = !this.isSortActive;
    if (this.isSortActive)
      this.sortOrder = this.sortOrder === 'asc' ? 'desc' : 'asc';
    else
      this.sortOrder = 'asc';

    this.loadBeers();
  }

  /**
   * Toggles the filtering on or off. Filtering is focused on pricePerLiter <= 2.00€ at the moment
   */
  toggleFilter(): void {
    this.isFilterActive = !this.isFilterActive;
    this.loadBeers();
  }

  /**
   * Makes the Sort Button Text customizable for future uses
   * @returns The String, to be shown inside of the button
   */
  getSortButtonText(): string {
    return 'Sort';
  }

  /**
   * Makes the Filter Button Text customizable for future uses
   * @returns The String, to be shown inside of the button
   */
  getFilterButtonText(): string {
    return 'Filter';
  }

  /**
   * Makes the View Button Text customizable for future uses
   * @returns The String, to be shown inside of the button
   */
  getViewButtonText(): string {
    return 'View';
  }
}
